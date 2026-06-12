$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Questions/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Questions/EditModal');
    var searchTimer;

    function htmlEncode(value) {
        return $('<div>').text(value || '').html();
    }

    function attributeEncode(value) {
        return htmlEncode(value)
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function renderActions(record) {
        var buttons = [
            '<button type="button" class="btn btn-sm btn-outline-primary question-details-button" data-question-id="' + record.id + '">' +
            htmlEncode(l('Details')) +
            '</button>'
        ];

        if (abp.auth.isGranted('Musharaka.Questions.Edit') && record.canEdit === true) {
            buttons.push(
                '<button type="button" class="btn btn-sm btn-outline-secondary ms-1 edit-question-button" data-question-id="' + record.id + '">' +
                htmlEncode(l('Edit')) +
                '</button>'
            );
        }

        if (abp.auth.isGranted('Musharaka.Questions.Delete') && record.canDelete === true) {
            buttons.push(
                '<button type="button" class="btn btn-sm btn-outline-danger ms-1 delete-question-button" data-question-id="' + record.id + '" data-question-title="' + attributeEncode(record.title) + '">' +
                htmlEncode(l('Delete')) +
                '</button>'
            );
        }

        return '<div class="text-nowrap">' + buttons.join('') + '</div>';
    }

    var dataTable = $('#QuestionsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "desc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(musharaka.questions.question.getList, function () {
                return {
                    filter: $('#Filter').val(),
                    courseId: $('#CourseId').val() || null,
                    tagId: $('#TagId').val() || null,
                    status: $('#Status').val() || null
                };
            }),
            columnDefs: [
                {
                    title: l('Actions'),
                    data: null,
                    orderable: false,
                    render: function (data, type, row) {
                        return renderActions(row || data || {});
                    }
                },
                {
                    title: l('QuestionTitle'),
                    data: "title",
                    render: function (data) {
                        return htmlEncode(data);
                    }
                },
                {
                    title: l('Course'),
                    data: "courseName",
                    orderable: false,
                    render: function (data) {
                        return data ? htmlEncode(data) : '<span class="text-muted">—</span>';
                    }
                },
                {
                    title: l('QuestionStatus'),
                    data: "status",
                    render: function (data) {
                        return data === null || data === undefined
                            ? '<span class="text-muted">—</span>'
                            : htmlEncode(l('Enum:QuestionStatus.' + data));
                    }
                },
                {
                    title: l('Tags'),
                    data: "tagNames",
                    orderable: false,
                    render: function (data) {
                        if (!data || data.length === 0) {
                            return '<span class="text-muted">—</span>';
                        }
                        return data.map(function (t) {
                            return '<span class="badge bg-secondary me-1">' + htmlEncode(t) + '</span>';
                        }).join('');
                    }
                },
                {
                    title: l('ViewCount'),
                    data: "viewCount",
                    render: function (data) {
                        return data === null || data === undefined ? 0 : data;
                    }
                },
                {
                    title: l('CreationTime'),
                    data: "creationTime",
                    dataFormat: "datetime"
                }
            ]
        })
    );

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        dataTable.ajax.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        dataTable.ajax.reload();
    });

    $('#QuestionsTable').on('click', '.question-details-button', function () {
        window.location = abp.appPath + 'Questions/Detail?id=' + $(this).attr('data-question-id');
    });

    $('#QuestionsTable').on('click', '.edit-question-button', function () {
        editModal.open({ id: $(this).attr('data-question-id') });
    });

    $('#QuestionsTable').on('click', '.delete-question-button', function () {
        var questionId = $(this).attr('data-question-id');
        var title = $(this).attr('data-question-title');

        abp.message.confirm(l('QuestionDeletionConfirmationMessage', title))
            .then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                musharaka.questions.question
                    .delete(questionId)
                    .then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        dataTable.ajax.reload();
                    });
            });
    });

    $('#NewQuestionButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('#Filter').on('input', function () {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            dataTable.ajax.reload();
        }, 300);
    });

    $('#CourseId, #TagId, #Status').change(function () {
        dataTable.ajax.reload();
    });

    $('#ClearFiltersButton').click(function (e) {
        e.preventDefault();
        $('#Filter').val('');
        $('#CourseId').val('');
        $('#TagId').val('');
        $('#Status').val('');
        dataTable.ajax.reload();
    });
});
