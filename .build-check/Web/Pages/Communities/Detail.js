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

    $('#DetailEditCommunityButton').on('click', function () {
        $('#DetailEditCommunityModal').modal('show');
    });

    $('#DetailEditCommunityIsPublic').on('change', function () {
        $('#DetailEditJoinCodeGroup').toggle(!this.checked);
    });

    $('#DetailEditCommunityModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        var isPublic = $('#DetailEditCommunityIsPublic').is(':checked');
        communityService.update($('#DetailCommunityId').val(), {
            name: $('#DetailEditCommunityName').val(),
            description: $('#DetailEditCommunityDescription').val(),
            courseId: $('#DetailEditCommunityCourseId').val() || null,
            rules: $('#DetailEditCommunityRules').val(),
            isPublic: isPublic,
            joinCode: isPublic ? '' : $('#DetailEditCommunityJoinCode').val()
        }).then(function () {
            abp.notify.success(l('CommunityUpdatedSuccessfully'));
            location.reload();
        });
    });

    $('#DetailDeleteCommunityButton').on('click', function () {
        var communityId = $(this).attr('data-community-id');
        var communityName = $(this).attr('data-community-name');

        abp.message.confirm(l('CommunityDeletionConfirmationMessage', communityName)).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            communityService.delete(communityId).then(function () {
                abp.notify.success(l('CommunityDeletedSuccessfully'));
                window.location = abp.appPath + 'Communities';
            });
        });
    });

    $('#DetailLeaveCommunityButton').on('click', function () {
        var communityId = $(this).attr('data-community-id');

        abp.message.confirm(l('LeaveCommunityConfirmationMessage')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            communityService.leave(communityId).then(function () {
                abp.notify.success(l('LeftCommunitySuccessfully'));
                window.location = abp.appPath + 'Communities';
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

        var joinCode = $('#DetailJoinCodeInput').val();
        if (!joinCode || !joinCode.trim()) {
            abp.message.warn(l('JoinCodeRequired'));
            return;
        }

        communityService.join({
            communityId: $('#DetailJoinCommunityId').val(),
            joinCode: joinCode.trim()
        }).then(function () {
            abp.notify.success(l('JoinedCommunitySuccessfully'));
            location.reload();
        });
    });
})();
