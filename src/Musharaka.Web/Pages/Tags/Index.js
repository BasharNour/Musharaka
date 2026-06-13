$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Tags/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Tags/EditModal');
    var searchTimer;

    var dataTable = $('#TagsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(musharaka.tags.tag.getList, function () {
                return {
                    filter: $('#TagFilter').val()
                };
            }),
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('Musharaka.Tags.Edit'),
                                action: function (data) {
                                    editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('Musharaka.Tags.Delete'),
                                confirmMessage: function (data) {
                                    return l('TagDeletionConfirmationMessage', data.record.name);
                                },
                                action: function (data) {
                                    musharaka.tags.tag
                                        .delete(data.record.id)
                                        .then(function () {
                                            abp.notify.success(l('DeletedSuccessfully'));
                                            dataTable.ajax.reload();
                                        });
                                }
                            }
                        ]
                    }
                },
                {
                    title: l('Name'),
                    data: "name"
                },
                {
                    title: l('TagSlug'),
                    data: "slug"
                },
                {
                    title: l('Description'),
                    data: "description"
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

    $('#NewTagButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('#TagFilter').on('input', function () {
        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            dataTable.ajax.reload();
        }, 300);
    });
});
