(function () {
    var l = abp.localization.getResource('Musharaka');
    var communityService = musharaka.communities.community;

    $('#NewCommunityButton').on('click', function () {
        $('#CreateCommunityModal').modal('show');
    });

    $('#CreateCommunityModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        var isPublic = $('#CommunityIsPublic').is(':checked');
        communityService.create({
            name: $('#CommunityName').val(),
            description: $('#CommunityDescription').val(),
            courseId: $('#CommunityCourseId').val() || null,
            rules: $('#CommunityRules').val(),
            isPublic: isPublic,
            joinCode: ''
        }).then(function () {
            abp.notify.success(l('CommunityCreatedSuccessfully'));
            location.reload();
        });
    });

    function isPublicCommunityButton($button) {
        return $button.attr('data-is-public') === 'true' || $button.data('isPublic') === true;
    }

    $('.join-community-button').on('click', function () {
        var $button = $(this);
        var communityId = $button.data('communityId') || $button.attr('data-community-id');

        if (isPublicCommunityButton($button)) {
            communityService.join({ communityId: communityId }).then(function () {
                abp.notify.success(l('JoinedCommunitySuccessfully'));
                location.reload();
            });
            return;
        }

        communityService.requestJoin(communityId).then(function () {
            abp.notify.success(l('JoinRequestSubmittedSuccessfully'));
            location.reload();
        });
    });

    $('.leave-community-button').on('click', function () {
        var communityId = $(this).attr('data-community-id');

        abp.message.confirm(l('LeaveCommunityConfirmationMessage')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            communityService.leave(communityId).then(function () {
                abp.notify.success(l('LeftCommunitySuccessfully'));
                location.reload();
            });
        });
    });

    $('.edit-community-button').on('click', function () {
        var $button = $(this);
        var isPublic = String($button.attr('data-community-is-public')).toLowerCase() === 'true';

        $('#EditCommunityId').val($button.attr('data-community-id'));
        $('#EditCommunityName').val($button.attr('data-community-name') || '');
        $('#EditCommunityDescription').val($button.attr('data-community-description') || '');
        $('#EditCommunityCourseId').val($button.attr('data-community-course-id') || '');
        $('#EditCommunityRules').val($button.attr('data-community-rules') || '');
        $('#EditCommunityIsPublic').prop('checked', isPublic);
        $('#EditCommunityModal').modal('show');
    });

    $('#EditCommunityModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        var isPublic = $('#EditCommunityIsPublic').is(':checked');
        communityService.update($('#EditCommunityId').val(), {
            name: $('#EditCommunityName').val(),
            description: $('#EditCommunityDescription').val(),
            courseId: $('#EditCommunityCourseId').val() || null,
            rules: $('#EditCommunityRules').val(),
            isPublic: isPublic,
            joinCode: ''
        }).then(function () {
            abp.notify.success(l('CommunityUpdatedSuccessfully'));
            location.reload();
        });
    });

    $('.delete-community-button').on('click', function () {
        var communityId = $(this).attr('data-community-id');
        var communityName = $(this).attr('data-community-name');

        abp.message.confirm(l('CommunityDeletionConfirmationMessage', communityName)).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            communityService.delete(communityId).then(function () {
                abp.notify.success(l('CommunityDeletedSuccessfully'));
                location.reload();
            });
        });
    });
})();
