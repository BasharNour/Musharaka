(function () {
    var l = abp.localization.getResource('Musharaka');
    var communityService = musharaka.communities.community;

    $('#NewCommunityButton').on('click', function () {
        $('#CreateCommunityModal').modal('show');
    });

    $('#CommunityIsPublic').on('change', function () {
        $('#JoinCodeGroup').toggle(!this.checked);
    });

    $('#EditCommunityIsPublic').on('change', function () {
        $('#EditJoinCodeGroup').toggle(!this.checked);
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
            joinCode: isPublic ? '' : $('#CommunityJoinCode').val()
        }).then(function () {
            abp.notify.success(l('CommunityCreatedSuccessfully'));
            location.reload();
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
        $('#EditCommunityJoinCode').val($button.attr('data-community-join-code') || '');
        $('#EditJoinCodeGroup').toggle(!isPublic);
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
            joinCode: isPublic ? '' : $('#EditCommunityJoinCode').val()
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

    function isPublicCommunityButton($button) {
        // Read the Razor-rendered attribute explicitly; avoid jQuery .data() casing pitfalls.
        return String($button.attr('data-is-public')).toLowerCase() === 'true';
    }

    $('.join-community-button').on('click', function () {
        var $button = $(this);
        var communityId = $button.attr('data-community-id');

        if (isPublicCommunityButton($button)) {
            communityService.join({
                communityId: communityId,
                joinCode: null
            }).then(function () {
                abp.notify.success(l('JoinedCommunitySuccessfully'));
                location.reload();
            });
            return;
        }

        $('#JoinCommunityId').val(communityId);
        $('#JoinCodeInput').val('');
        $('#JoinCodeModal').modal('show');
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

    $('#JoinCodeModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        var joinCode = $('#JoinCodeInput').val();
        if (!joinCode || !joinCode.trim()) {
            abp.message.warn(l('JoinCodeRequired'));
            return;
        }

        communityService.join({
            communityId: $('#JoinCommunityId').val(),
            joinCode: joinCode.trim()
        }).then(function () {
            abp.notify.success(l('JoinedCommunitySuccessfully'));
            location.reload();
        });
    });
})();
