$(function () {
    var l = abp.localization.getResource('Musharaka');
    var questionId = $('#QuestionId').val();
    var questionEditModal = new abp.ModalManager(abp.appPath + 'Questions/EditModal');
    var createModal = new abp.ModalManager(abp.appPath + 'Questions/CreateAnswerModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Questions/EditAnswerModal');
    var editCommentModal = new abp.ModalManager(abp.appPath + 'Questions/EditCommentModal');

    $('#NewAnswerButton').click(function (e) {
        e.preventDefault();
        createModal.open({ questionId: questionId });
    });

    createModal.onResult(function () {
        abp.notify.success(l('CreatedSuccessfully'));
        location.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        location.reload();
    });

    editCommentModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        location.reload();
    });

    questionEditModal.onResult(function () {
        abp.notify.success(l('SavedSuccessfully'));
        location.reload();
    });

    $('.edit-question-button').click(function (e) {
        e.preventDefault();
        questionEditModal.open({ id: questionId });
    });

    $('.delete-question-button').click(function (e) {
        e.preventDefault();

        abp.message.confirm(l('QuestionDeletionConfirmationMessage', $('.mk-post-title').text()))
            .then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                musharaka.questions.question
                    .delete(questionId)
                    .then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        window.location = abp.appPath + 'Questions';
                    });
            });
    });

    $('.edit-answer-button').click(function (e) {
        e.preventDefault();
        editModal.open({ id: $(this).data('answer-id') });
    });

    $('.delete-answer-button').click(function (e) {
        e.preventDefault();
        var answerId = $(this).data('answer-id');

        abp.message.confirm(l('AnswerDeletionConfirmationMessage'))
            .then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                musharaka.answers.answer
                    .delete(answerId)
                    .then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        location.reload();
                    });
            });
    });

    $('.accept-answer-button').click(function (e) {
        e.preventDefault();
        var answerId = $(this).data('answer-id');

        musharaka.answers.answer
            .acceptAnswer(answerId)
            .then(function () {
                abp.notify.success(l('AnswerAcceptedSuccessfully'));
                location.reload();
            });
    });

    $('.add-question-comment-button').click(function (e) {
        e.preventDefault();
        var $body = $('#QuestionCommentBody');
        var body = $body.val();

        if (!body || !body.trim()) {
            abp.message.warn(l('CommentBodyRequired'));
            return;
        }

        musharaka.comments.comment
            .createForQuestion(questionId, { body: body })
            .then(function () {
                abp.notify.success(l('CreatedSuccessfully'));
                location.reload();
            });
    });

    $('.add-answer-comment-button').click(function (e) {
        e.preventDefault();
        var $button = $(this);
        var answerId = $button.data('answer-id');
        var $body = $button.closest('.comments-section').find('.answer-comment-body');
        var body = $body.val();

        if (!body || !body.trim()) {
            abp.message.warn(l('CommentBodyRequired'));
            return;
        }

        musharaka.comments.comment
            .createForAnswer(answerId, { body: body })
            .then(function () {
                abp.notify.success(l('CreatedSuccessfully'));
                location.reload();
            });
    });

    $('.edit-comment-button').click(function (e) {
        e.preventDefault();
        editCommentModal.open({ id: $(this).data('comment-id') });
    });

    $('.delete-comment-button').click(function (e) {
        e.preventDefault();
        var commentId = $(this).data('comment-id');

        abp.message.confirm(l('CommentDeletionConfirmationMessage'))
            .then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                musharaka.comments.comment
                    .delete(commentId)
                    .then(function () {
                        abp.notify.success(l('DeletedSuccessfully'));
                        location.reload();
                    });
            });
    });

    $('.vote-button').click(function (e) {
        e.preventDefault();

        var $button = $(this);
        var targetType = parseInt($button.data('target-type'));
        var voteValue = parseInt($button.data('vote-value'));
        var targetQuestionId = $button.data('question-id');
        var targetAnswerId = $button.data('answer-id');
        var scoreSelector = $button.data('score-selector');

        var input = {
            targetType: targetType,
            value: voteValue,
            questionId: targetType === 0 ? targetQuestionId : null,
            answerId: targetType === 1 ? targetAnswerId : null
        };

        musharaka.votes.vote
            .vote(input)
            .then(function () {
                var scoreRequest = targetType === 0
                    ? musharaka.votes.vote.getQuestionScore(targetQuestionId)
                    : musharaka.votes.vote.getAnswerScore(targetAnswerId);

                scoreRequest.then(function (score) {
                    $(scoreSelector).text(score);
                });
            });
    });
});
