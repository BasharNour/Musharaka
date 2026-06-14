$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Courses/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Courses/EditModal');
    var resourceService = musharaka.courses.courseResource;
    var selectedCourseId;
    var selectedCourseName;
    var searchTimer;

    var dataTable = $('#CoursesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(musharaka.courses.course.getList, function () {
                return {
                    filter: $('#CourseFilter').val()
                };
            }),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Resources'),
                                    visible: abp.auth.isGranted('Musharaka.Courses.Resources'),
                                    action: function (data) {
                                        openResources(data.record.id, data.record.name);
                                    }
                                },
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('Musharaka.Courses.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('Musharaka.Courses.Delete'),
                                    confirmMessage: function (data) {
                                        return l('CourseDeletionConfirmationMessage', data.record.name);
                                    },
                                    action: function (data) {
                                        musharaka.courses.course
                                            .delete(data.record.id)
                                            .then(function() {
                                                abp.notify.success(l('DeletedSuccessfully'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                }
                            ]
                    }
                },
                {
                    title: l('CourseCode'),
                    data: "code"
                },
                {
                    title: l('Name'),
                    data: "name"
                },
                {
                    title: l('Description'),
                    data: "description"
                },
                {
                    title: l('CreationTime'), data: "creationTime",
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

    $('#NewCourseButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('#CourseFilter').on('input', function () {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            dataTable.ajax.reload();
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
                var $item = $('<div class="mk-card p-3"></div>');
                var $header = $('<div class="d-flex justify-content-between align-items-start gap-2"></div>');
                var $text = $('<div></div>');

                $('<h6 class="fw-bold mb-1"></h6>').text(resource.title).appendTo($text);
                if (resource.description) {
                    $('<p class="mk-muted small mb-2"></p>').text(resource.description).appendTo($text);
                }
                $('<a class="btn btn-sm btn-outline-primary" target="_blank" rel="noopener"></a>')
                    .attr('href', resource.url)
                    .text(l('OpenResource'))
                    .appendTo($text);

                $header.append($text);

                if (abp.auth.isGranted('Musharaka.Courses.Resources.Edit') || abp.auth.isGranted('Musharaka.Courses.Resources.Delete')) {
                    var $actions = $('<div class="btn-group btn-group-sm"></div>');
                    if (abp.auth.isGranted('Musharaka.Courses.Resources.Edit')) {
                        $('<button type="button" class="btn btn-outline-secondary"></button>')
                            .text(l('Edit'))
                            .on('click', function () {
                                openResourceForm(resource);
                            })
                            .appendTo($actions);
                    }
                    if (abp.auth.isGranted('Musharaka.Courses.Resources.Delete')) {
                        $('<button type="button" class="btn btn-outline-danger"></button>')
                            .text(l('Delete'))
                            .on('click', function () {
                                deleteResource(resource);
                            })
                            .appendTo($actions);
                    }
                    $header.append($actions);
                }

                $item.append($header);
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
            });
        });
    }
});
