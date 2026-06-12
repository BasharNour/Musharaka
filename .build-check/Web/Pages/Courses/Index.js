$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Courses/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Courses/EditModal');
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
});
