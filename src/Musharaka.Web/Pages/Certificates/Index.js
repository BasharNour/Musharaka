(function () {
    var l = abp.localization.getResource('Musharaka');

    var $overlay = $('#CertificatePreviewOverlay');

    function openPreview($btn) {
        $('#PreviewTitle').text($btn.data('title') || '');
        $('#PreviewLevel').text($btn.data('level') || '');
        $('#PreviewDescription').text($btn.data('description') || '');
        $overlay.css('display', 'flex');
        document.body.classList.add('mk-cert-preview-open');
    }

    function closePreview() {
        $overlay.hide();
        document.body.classList.remove('mk-cert-preview-open');
    }

    $(document).on('click', '.mk-cert-preview-btn', function () {
        openPreview($(this));
    });

    $('#CloseCertificatePreview').on('click', closePreview);

    $overlay.on('click', function (e) {
        if (e.target === this) {
            closePreview();
        }
    });

    $('#PrintCertificateButton').on('click', function () {
        window.print();
    });

    if (!window.musharaka || !musharaka.achievements) {
        return;
    }

    var achievementCreateModal = new abp.ModalManager(abp.appPath + 'Achievements/AchievementCreateModal');
    var achievementEditModal = new abp.ModalManager(abp.appPath + 'Achievements/AchievementEditModal');
    var certificateCreateModal = new abp.ModalManager(abp.appPath + 'Achievements/CertificateRuleCreateModal');
    var certificateEditModal = new abp.ModalManager(abp.appPath + 'Achievements/CertificateRuleEditModal');

    function reloadOnResult(modal, messageKey) {
        modal.onResult(function () {
            abp.notify.success(l(messageKey));
            location.reload();
        });
    }

    reloadOnResult(achievementCreateModal, 'RuleCreatedSuccessfully');
    reloadOnResult(achievementEditModal, 'RuleUpdatedSuccessfully');
    reloadOnResult(certificateCreateModal, 'RuleCreatedSuccessfully');
    reloadOnResult(certificateEditModal, 'RuleUpdatedSuccessfully');

    $('#NewAchievementButton').on('click', function () {
        achievementCreateModal.open();
    });

    $('#NewCertificateRuleButton').on('click', function () {
        certificateCreateModal.open();
    });

    $(document).on('click', '.edit-achievement-button', function () {
        achievementEditModal.open({ id: $(this).attr('data-id') });
    });

    $(document).on('click', '.edit-certificate-button', function () {
        certificateEditModal.open({ id: $(this).attr('data-id') });
    });

    function toggleRule(service, id, isActive, title) {
        if (isActive) {
            abp.message.confirm(l('RuleDisableConfirmation', title)).then(function (confirmed) {
                if (confirmed) {
                    service.setActive(id, false).then(function () {
                        abp.notify.success(l('RuleDisabledSuccessfully'));
                        location.reload();
                    });
                }
            });
        } else {
            service.setActive(id, true).then(function () {
                abp.notify.success(l('RuleEnabledSuccessfully'));
                location.reload();
            });
        }
    }

    function deleteRule(service, id, title) {
        abp.message.confirm(l('RuleDeleteConfirmation', title)).then(function (confirmed) {
            if (confirmed) {
                service.delete(id).then(function () {
                    abp.notify.success(l('RuleDeletedSuccessfully'));
                    location.reload();
                });
            }
        });
    }

    $(document).on('click', '.toggle-achievement-button', function () {
        var $b = $(this);
        toggleRule(musharaka.achievements.achievementRule, $b.attr('data-id'), $b.attr('data-active') === 'true', $b.attr('data-title'));
    });

    $(document).on('click', '.delete-achievement-button', function () {
        var $b = $(this);
        deleteRule(musharaka.achievements.achievementRule, $b.attr('data-id'), $b.attr('data-title'));
    });

    $(document).on('click', '.toggle-certificate-button', function () {
        var $b = $(this);
        toggleRule(musharaka.achievements.certificateRule, $b.attr('data-id'), $b.attr('data-active') === 'true', $b.attr('data-title'));
    });

    $(document).on('click', '.delete-certificate-button', function () {
        var $b = $(this);
        deleteRule(musharaka.achievements.certificateRule, $b.attr('data-id'), $b.attr('data-title'));
    });
})();
