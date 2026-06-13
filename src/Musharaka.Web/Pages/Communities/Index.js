(function () {
    var l = abp.localization.getResource('Musharaka');
    var communityService = musharaka.communities.community;

    $('#NewCommunityButton').on('click', function () {
        $('#CreateCommunityModal').modal('show');
    });

    $('#CommunityIsPublic').on('change', function () {
        $('#JoinCodeGroup').toggle(!this.checked);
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
            joinCode: isPublic ? null : $('#CommunityJoinCode').val()
        }).then(function () {
            abp.notify.success(l('CommunityCreatedSuccessfully'));
            location.reload();
        });
    });

    $('.join-community-button').on('click', function () {
        var communityId = $(this).data('community-id');
        var isPublic = $(this).data('is-public');

        if (isPublic) {
            communityService.join({ communityId: communityId }).then(function () {
                abp.notify.success(l('JoinedCommunitySuccessfully'));
                location.reload();
            });
            return;
        }

        $('#JoinCommunityId').val(communityId);
        $('#JoinCodeInput').val('');
        $('#JoinCodeModal').modal('show');
    });

    $('#JoinCodeModal').on('click', '.btn-primary', function (e) {
        if ($(e.target).closest('[data-bs-dismiss]').length) {
            return;
        }

        communityService.join({
            communityId: $('#JoinCommunityId').val(),
            joinCode: $('#JoinCodeInput').val()
        }).then(function () {
            abp.notify.success(l('JoinedCommunitySuccessfully'));
            location.reload();
        });
    });
})();
