$(function () {
    var l = abp.localization.getResource('Musharaka');
    var createModal = new abp.ModalManager(abp.appPath + 'Challenges/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Challenges/EditModal');

    createModal.onResult(function () {
        abp.notify.success(l('ChallengeCreatedSuccessfully'));
        location.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('ChallengeUpdatedSuccessfully'));
        location.reload();
    });

    $('#NewChallengeButton').on('click', function (e) {
        e.preventDefault();
        createModal.open();
    });

    $('.edit-challenge-button').on('click', function (e) {
        e.preventDefault();
        editModal.open({ id: $(this).attr('data-challenge-id') });
    });

    $('.delete-challenge-button').on('click', function (e) {
        e.preventDefault();

        var challengeId = $(this).attr('data-challenge-id');
        var title = $(this).attr('data-challenge-title');

        abp.message.confirm(l('ChallengeDeletionConfirmationMessage', title)).then(function (confirmed) {
            if (!confirmed) {
                return;
            }

            musharaka.challenges.challenge
                .delete(challengeId)
                .then(function () {
                    abp.notify.success(l('ChallengeDeletedSuccessfully'));
                    location.reload();
                });
        });
    });
});
