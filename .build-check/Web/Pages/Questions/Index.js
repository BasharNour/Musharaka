$(function () {
    var l = abp.localization.getResource('Musharaka');
    var lAbpUi = abp.localization.getResource('AbpUi');
    var createModal = new abp.ModalManager(abp.appPath + 'Questions/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Questions/EditModal');
    var searchTimer;
    var pageSize = 10;
    var currentPage = 0;
    var totalCount = 0;
    var isLoading = false;

    $('.questions-loading-text').text(lAbpUi('LoadingWithThreeDot'));

    function escapeHtml(text) {
        return $('<div>').text(text || '').html();
    }

    function truncateBody(body, maxLength) {
        if (!body) {
            return '';
        }

        var normalized = String(body).replace(/\s+/g, ' ').trim();
        if (normalized.length <= maxLength) {
            return normalized;
        }

        return normalized.substring(0, maxLength).trim() + '…';
    }

    function formatDateTime(value) {
        if (!value) {
            return '';
        }

        return abp.clock.normalizeToLocaleString(value);
    }

    function getFilterInput() {
        var statusValue = $('#Status').val();
        return {
            filter: $('#Filter').val() || null,
            courseId: $('#CourseId').val() || null,
            tagId: $('#TagId').val() || null,
            status: statusValue === '' ? null : parseInt(statusValue, 10)
        };
    }

    function buildTagsHtml(tagNames) {
        if (!tagNames || !tagNames.length) {
            return '<span class="text-muted small">—</span>';
        }

        return tagNames.map(function (tag) {
            return '<span class="mk-tag-badge">' + escapeHtml(tag) + '</span>';
        }).join('');
    }

    function buildActionMenu(question, detailUrl) {
        var menuItems = '<li><a class="dropdown-item" href="' + detailUrl + '">' + escapeHtml(l('Details')) + '</a></li>';

        if (question.canEdit) {
            menuItems += '<li><button type="button" class="dropdown-item question-edit-btn" data-question-id="' + question.id + '">' + escapeHtml(l('Edit')) + '</button></li>';
        }

        if (question.canDelete) {
            menuItems += '<li><button type="button" class="dropdown-item text-danger question-delete-btn" data-question-id="' + question.id + '">' + escapeHtml(l('Delete')) + '</button></li>';
        }

        return menuItems;
    }

    function buildQuestionCard(question) {
        var detailUrl = abp.appPath + 'Questions/Detail?id=' + question.id;
        var statusLabel = l('Enum:QuestionStatus.' + question.status);
        var excerpt = truncateBody(question.body, 160);
        var excerptHtml = excerpt
            ? '<p class="mk-question-excerpt mb-2">' + escapeHtml(excerpt) + '</p>'
            : '';
        var authorMeta = question.authorName
            ? '<span class="mk-meta-pill"><i class="fa fa-user"></i>' + escapeHtml(question.authorName) + '</span>'
            : '';

        return (
            '<article class="mk-question-card" data-question-id="' + question.id + '">' +
                '<div class="mk-question-card-layout">' +
                    '<div class="mk-question-stats">' +
                        '<div class="mk-question-stat">' +
                            '<span class="mk-question-stat-value">' + (question.viewCount != null ? question.viewCount : 0) + '</span>' +
                            '<span class="mk-question-stat-label">' + escapeHtml(l('ViewCount')) + '</span>' +
                        '</div>' +
                    '</div>' +
                    '<div class="mk-question-body flex-grow-1 min-width-0">' +
                        '<div class="d-flex justify-content-between align-items-start gap-2 mb-1">' +
                            '<h3 class="mk-question-title mb-0">' +
                                '<a href="' + detailUrl + '">' + escapeHtml(question.title) + '</a>' +
                            '</h3>' +
                            '<div class="dropdown flex-shrink-0">' +
                                '<button class="btn btn-sm btn-outline-secondary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">' +
                                    escapeHtml(l('Actions')) +
                                '</button>' +
                                '<ul class="dropdown-menu dropdown-menu-end">' + buildActionMenu(question, detailUrl) + '</ul>' +
                            '</div>' +
                        '</div>' +
                        excerptHtml +
                        '<div class="mk-question-meta d-flex flex-wrap align-items-center gap-2 mb-2">' +
                            '<span class="mk-course-pill"><i class="fa fa-graduation-cap"></i>' + escapeHtml(question.courseName || '') + '</span>' +
                            '<span class="mk-status mk-status-' + question.status + '">' + escapeHtml(statusLabel) + '</span>' +
                            authorMeta +
                            '<span class="mk-meta-pill"><i class="fa fa-clock"></i>' + escapeHtml(formatDateTime(question.creationTime)) + '</span>' +
                        '</div>' +
                        '<div class="mk-question-tags">' + buildTagsHtml(question.tagNames) + '</div>' +
                    '</div>' +
                '</div>' +
            '</article>'
        );
    }

    function setLoading(loading) {
        isLoading = loading;
        $('#QuestionsLoading').toggleClass('d-none', !loading);

        if (loading) {
            $('#QuestionsFeed').empty();
            $('#QuestionsEmpty').addClass('d-none');
            $('#QuestionsPagination').addClass('d-none');
        }
    }

    function renderQuestions(items) {
        var $feed = $('#QuestionsFeed');
        $feed.empty();

        if (!items || items.length === 0) {
            $('#QuestionsEmpty').removeClass('d-none');
            $('#QuestionsPagination').addClass('d-none');
            return;
        }

        $('#QuestionsEmpty').addClass('d-none');

        items.forEach(function (question) {
            $feed.append(buildQuestionCard(question));
        });
    }

    function renderPagination() {
        var totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
        var pageDisplay = currentPage + 1;
        var prevDisabled = currentPage <= 0 ? ' disabled' : '';
        var nextDisabled = currentPage >= totalPages - 1 ? ' disabled' : '';

        $('#QuestionsPagination')
            .removeClass('d-none')
            .html(
                '<button type="button" class="btn btn-outline-secondary btn-sm" id="QuestionsPrevPage"' + prevDisabled + '>' + escapeHtml(lAbpUi('PagerPrevious')) + '</button>' +
                '<span class="text-muted small">' + pageDisplay + ' / ' + totalPages + ' · ' + totalCount + '</span>' +
                '<button type="button" class="btn btn-outline-secondary btn-sm" id="QuestionsNextPage"' + nextDisabled + '>' + escapeHtml(lAbpUi('PagerNext')) + '</button>'
            );
    }

    function loadQuestions(page) {
        if (isLoading) {
            return;
        }

        currentPage = Math.max(0, page || 0);
        setLoading(true);

        var input = getFilterInput();
        input.skipCount = currentPage * pageSize;
        input.maxResultCount = pageSize;
        input.sorting = 'CreationTime desc';

        musharaka.questions.question.getList(input)
            .then(function (result) {
                totalCount = result.totalCount || 0;
                var items = result.items || [];

                if (items.length === 0 && totalCount > 0 && currentPage > 0) {
                    loadQuestions(Math.max(0, Math.ceil(totalCount / pageSize) - 1));
                    return;
                }

                renderQuestions(items);

                if (totalCount > 0) {
                    renderPagination();
                } else {
                    $('#QuestionsPagination').addClass('d-none');
                }
            })
            .always(function () {
                setLoading(false);
            });
    }

    $('#QuestionsFeed').on('click', '.question-edit-btn', function (e) {
        e.preventDefault();
        editModal.open({ id: $(this).data('question-id') });
    });

    $('#QuestionsFeed').on('click', '.question-delete-btn', function (e) {
        e.preventDefault();

        var questionId = $(this).data('question-id');
        var questionTitle = $(this).closest('.mk-question-card').find('.mk-question-title a').text();

        abp.message.confirm(l('QuestionDeletionConfirmationMessage', questionTitle))
            .then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                musharaka.questions.question
                    .delete(questionId)
                    .then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        loadQuestions(currentPage);
                    });
            });
    });

    $('#QuestionsFeed').on('dblclick', '.mk-question-card', function (e) {
        if ($(e.target).closest('a, button, input, select, textarea, .dropdown, .dropdown-menu').length) {
            return;
        }

        var questionId = $(this).data('question-id');
        if (questionId) {
            window.location.href = abp.appPath + 'Questions/Detail?id=' + questionId;
        }
    });

    $('#QuestionsPagination').on('click', '#QuestionsPrevPage', function () {
        if ($(this).is(':disabled') || currentPage <= 0) {
            return;
        }

        loadQuestions(currentPage - 1);
    });

    $('#QuestionsPagination').on('click', '#QuestionsNextPage', function () {
        if ($(this).is(':disabled')) {
            return;
        }

        var totalPages = Math.ceil(totalCount / pageSize);
        if (currentPage >= totalPages - 1) {
            return;
        }

        loadQuestions(currentPage + 1);
    });

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        loadQuestions(0);
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        loadQuestions(currentPage);
    });

    $('#NewQuestionButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('#Filter').on('input', function () {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            loadQuestions(0);
        }, 300);
    });

    $('#CourseId, #TagId, #Status').change(function () {
        loadQuestions(0);
    });

    $('#ClearFiltersButton').click(function (e) {
        e.preventDefault();
        $('#Filter').val('');
        $('#CourseId').val('');
        $('#TagId').val('');
        $('#Status').val('');
        loadQuestions(0);
    });

    loadQuestions(0);
});
