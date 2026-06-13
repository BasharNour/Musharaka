(function () {
    var l = abp.localization.getResource('Musharaka');
    var communityService = musharaka.communities.community;

    $('#NewPostButton').on('click', function () {
        $('#PostCommunityId').val($(this).data('community-id'));
        $('#PostChannelId').val($(this).data('channel-id'));
        $('#PostTitle').val('');
        $('#PostBody').val('');
        $('#NewPostModal').modal('show');
    });

    $('#NewPostModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        communityService.createPost({
            communityId: $('#PostCommunityId').val(),
            channelId: $('#PostChannelId').val(),
            title: $('#PostTitle').val(),
            body: $('#PostBody').val()
        }).then(function () {
            abp.notify.success(l('PostCreatedSuccessfully'));
            location.reload();
        });
    });

    $('.edit-post-button').on('click', function () {
        $('#EditPostId').val($(this).data('post-id'));
        $('#EditPostTitle').val($(this).data('title') || '');
        $('#EditPostBody').val($(this).data('body') || '');
        $('#EditPostModal').modal('show');
    });

    $('#EditPostModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        communityService.updatePost($('#EditPostId').val(), {
            title: $('#EditPostTitle').val(),
            body: $('#EditPostBody').val()
        }).then(function () {
            abp.notify.success(l('PostUpdatedSuccessfully'));
            location.reload();
        });
    });

    $('.delete-post-button').on('click', function () {
        var postId = $(this).data('post-id');
        abp.message.confirm(l('AreYouSureToDelete')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            communityService.deletePost(postId).then(function () {
                abp.notify.success(l('PostDeletedSuccessfully'));
                location.reload();
            });
        });
    });

    $('#DetailJoinPrivateButton').on('click', function () {
        $('#DetailJoinCommunityId').val($(this).data('community-id'));
        $('#DetailJoinCodeInput').val('');
        $('#DetailJoinCodeModal').modal('show');
    });

    $('#DetailJoinCodeModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        communityService.join({
            communityId: $('#DetailJoinCommunityId').val(),
            joinCode: $('#DetailJoinCodeInput').val()
        }).then(function () {
            abp.notify.success(l('JoinedCommunitySuccessfully'));
            location.reload();
        });
    });
})();
