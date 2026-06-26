$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Courses/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Courses/EditModal');
    var courseService = musharaka.courses.course;
    var resourceService = musharaka.courses.courseResource;
    var selectedCourseId;
    var selectedCourseName;
    var searchTimer;

    var canEditCourse = abp.auth.isGranted('Musharaka.Courses.Edit');
    var canDeleteCourse = abp.auth.isGranted('Musharaka.Courses.Delete');
    var canViewResources = abp.auth.isGranted('Musharaka.Courses.Resources');
    var canEditResource = abp.auth.isGranted('Musharaka.Courses.Resources.Edit');
    var canDeleteResource = abp.auth.isGranted('Musharaka.Courses.Resources.Delete');
    var canCreateResource = abp.auth.isGranted('Musharaka.Courses.Resources.Create');

    function escapeHtml(value) {
        return $('<div></div>').text(value == null ? '' : value).html();
    }

    function getCourseInitials(name, code) {
        var stopWords = { a: 1, an: 1, the: 1, and: 1, of: 1, for: 1, to: 1, in: 1 };
        var trimmedName = (name || '').trim();

        if (trimmedName) {
            var words = trimmedName.split(/\s+/).filter(function (w) {
                return w && !stopWords[w.toLowerCase()];
            });
            if (!words.length) {
                words = trimmedName.split(/\s+/);
            }
            if (words.length >= 2) {
                return (words[0].charAt(0) + words[1].charAt(0)).toUpperCase();
            }
            if (words[0].length >= 2) {
                return words[0].substring(0, 2).toUpperCase();
            }
            if (words[0].length === 1) {
                return words[0].toUpperCase();
            }
        }

        var trimmedCode = (code || '').trim();
        if (trimmedCode.length >= 2) {
            return trimmedCode.substring(0, 2).toUpperCase();
        }
        if (trimmedCode.length === 1) {
            return trimmedCode.toUpperCase();
        }

        return 'C';
    }

    function loadCourses() {
        $('#CoursesLoading').show();
        $('#CoursesEmpty').hide();

        courseService.getList({
            filter: $('#CourseFilter').val(),
            maxResultCount: 200,
            sorting: 'Code'
        }).then(function (result) {
            $('#CoursesLoading').hide();
            var courses = (result && result.items) || [];
            renderCourses(courses);
        }).catch(function () {
            $('#CoursesLoading').hide();
        });
    }

    function renderCourses(courses) {
        var $grid = $('#CoursesGrid');
        $grid.empty();

        if (!courses.length) {
            $('#CoursesEmpty').show();
            return;
        }

        $('#CoursesEmpty').hide();

        courses.forEach(function (course) {
            var initial = getCourseInitials(course.name, course.code);

            var $card = $('<div class="mk-course-card"></div>');

            var $banner = $('<div class="mk-course-card-banner"></div>');
            $banner.append($('<span class="mk-course-card-initial"></span>').text(initial));
            $banner.append($('<span class="mk-course-card-code"></span>').text(course.code || ''));
            $card.append($banner);

            var $body = $('<div class="mk-course-card-body"></div>');
            $body.append($('<h3 class="mk-course-card-title"></h3>').text(course.name || ''));

            if (course.description) {
                $body.append($('<p class="mk-course-card-desc"></p>').text(course.description));
            }

            var $meta = $('<div class="mk-course-card-meta"></div>');
            var $resourceMeta = $('<span class="mk-course-card-stat" data-course-resource-count="' + course.id + '"><i class="fa fa-link"></i><span class="mk-course-card-stat-value">…</span> ' + escapeHtml(l('Resources')) + '</span>');
            $meta.append($resourceMeta);
            $body.append($meta);

            var $actions = $('<div class="mk-course-card-actions"></div>');

            if (canViewResources) {
                $('<button type="button" class="btn btn-sm btn-primary"></button>')
                    .html('<i class="fa fa-book-open me-1"></i>' + escapeHtml(l('Resources')))
                    .on('click', function () {
                        openResources(course.id, course.name);
                    })
                    .appendTo($actions);
            }

            if (canEditCourse) {
                $('<button type="button" class="btn btn-sm btn-outline-secondary"></button>')
                    .text(l('Edit'))
                    .on('click', function () {
                        editModal.open({ id: course.id });
                    })
                    .appendTo($actions);
            }

            if (canDeleteCourse) {
                $('<button type="button" class="btn btn-sm btn-outline-danger"></button>')
                    .text(l('Delete'))
                    .on('click', function () {
                        deleteCourse(course);
                    })
                    .appendTo($actions);
            }

            $body.append($actions);
            $card.append($body);
            $grid.append($card);

            if (canViewResources) {
                loadResourceCount(course.id);
            } else {
                $resourceMeta.find('.mk-course-card-stat-value').text('0');
            }
        });
    }

    function loadResourceCount(courseId) {
        resourceService.getListByCourseId(courseId).then(function (resources) {
            var count = (resources && resources.length) || 0;
            $('[data-course-resource-count="' + courseId + '"]')
                .find('.mk-course-card-stat-value')
                .text(count);
        }).catch(function () {
            $('[data-course-resource-count="' + courseId + '"]')
                .find('.mk-course-card-stat-value')
                .text('0');
        });
    }

    function deleteCourse(course) {
        abp.message.confirm(l('CourseDeletionCascadeConfirmationMessage')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            courseService.delete(course.id).then(function () {
                abp.notify.success(l('DeletedSuccessfully'));
                loadCourses();
            }).catch(function (error) {
                var apiError = error && error.responseJSON && error.responseJSON.error;
                var message = (apiError && apiError.message) || (error && error.message);
                if (message) {
                    var localized = l(message);
                    if (localized && localized !== message) {
                        message = localized;
                    }
                }
                abp.message.error(message || l('CourseCannotBeDeletedBecauseRelatedData'));
            });
        });
    }

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        loadCourses();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        loadCourses();
    });

    $('#NewCourseButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('#CourseFilter').on('input', function () {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            loadCourses();
        }, 300);
    });

    function openResources(courseId, courseName) {
        selectedCourseId = courseId;
        selectedCourseName = courseName;
        $('#CourseResourcesCourseName').text(courseName);
        $('#CourseResourcesModal').modal('show');
        loadResources();
    }

    function loadResources() {
        resourceService.getListByCourseId(selectedCourseId).then(function (resources) {
            var $list = $('#CourseResourcesList');
            $list.empty();

            $('#NoCourseResourcesMessage').toggle(!resources || resources.length === 0);

            (resources || []).forEach(function (resource) {
                var $item = $('<div class="mk-resource-item"></div>');

                var $icon = $('<div class="mk-resource-item-icon"><i class="fa fa-link"></i></div>');
                $item.append($icon);

                var $text = $('<div class="mk-resource-item-text"></div>');
                $('<div class="mk-resource-item-title"></div>').text(resource.title).appendTo($text);
                if (resource.description) {
                    $('<div class="mk-resource-item-desc"></div>').text(resource.description).appendTo($text);
                }
                $item.append($text);

                var $actions = $('<div class="mk-resource-item-actions"></div>');
                $('<a class="btn btn-sm btn-outline-primary" target="_blank" rel="noopener"></a>')
                    .attr('href', resource.url)
                    .html('<i class="fa fa-external-link-alt me-1"></i>' + escapeHtml(l('OpenResource')))
                    .appendTo($actions);

                if (canEditResource) {
                    $('<button type="button" class="btn btn-sm btn-outline-secondary"></button>')
                        .text(l('Edit'))
                        .on('click', function () {
                            openResourceForm(resource);
                        })
                        .appendTo($actions);
                }
                if (canDeleteResource) {
                    $('<button type="button" class="btn btn-sm btn-outline-danger"></button>')
                        .text(l('Delete'))
                        .on('click', function () {
                            deleteResource(resource);
                        })
                        .appendTo($actions);
                }

                $item.append($actions);
                $list.append($item);
            });
        });
    }

    function openResourceForm(resource) {
        $('#CourseResourceId').val(resource ? resource.id : '');
        $('#CourseResourceCourseId').val(selectedCourseId);
        $('#CourseResourceTitle').val(resource ? resource.title : '');
        $('#CourseResourceDescription').val(resource ? resource.description : '');
        $('#CourseResourceUrl').val(resource ? resource.url : '');
        $('#CourseResourceFormModalLabel').text(resource ? l('EditCourseResource') : l('AddCourseResource'));
        $('#CourseResourceFormModal').modal('show');
    }

    $('#AddCourseResourceButton').on('click', function () {
        openResourceForm(null);
    });

    $('#SaveCourseResourceButton').on('click', function () {
        var input = {
            courseId: $('#CourseResourceCourseId').val(),
            title: $('#CourseResourceTitle').val(),
            description: $('#CourseResourceDescription').val(),
            type: 0,
            url: $('#CourseResourceUrl').val()
        };
        var resourceId = $('#CourseResourceId').val();
        var request = resourceId
            ? resourceService.update(resourceId, input)
            : resourceService.create(input);

        request.then(function () {
            abp.notify.success(resourceId ? l('CourseResourceUpdatedSuccessfully') : l('CourseResourceCreatedSuccessfully'));
            $('#CourseResourceFormModal').modal('hide');
            loadResources();
            loadResourceCount(selectedCourseId);
        });
    });

    function deleteResource(resource) {
        abp.message.confirm(l('CourseResourceDeletionConfirmationMessage', resource.title)).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            resourceService.delete(resource.id).then(function () {
                abp.notify.success(l('CourseResourceDeletedSuccessfully'));
                loadResources();
                loadResourceCount(selectedCourseId);
            });
        });
    }

    loadCourses();
});
