(function () {
    var aiService = musharaka.aiAssistant.aiAssistant;

    function appendMessage(text, isUser) {
        var cssClass = isUser ? 'mk-ai-message-user' : 'mk-ai-message-bot';
        $('#AiChatMessages').append('<div class="mk-ai-message ' + cssClass + '">' + abp.utils.htmlEscape(text) + '</div>');
        $('#AiChatMessages').scrollTop($('#AiChatMessages')[0].scrollHeight);
    }

    function ask(prompt) {
        if (!prompt) {
            return;
        }

        appendMessage(prompt, true);

        aiService.ask({ prompt: prompt }).then(function (result) {
            appendMessage(result.reply, false);
        });
    }

    $('#AiSendButton').on('click', function () {
        var prompt = $('#AiPromptInput').val();
        $('#AiPromptInput').val('');
        ask(prompt);
    });

    $('#AiPromptInput').on('keypress', function (e) {
        if (e.which === 13) {
            $('#AiSendButton').click();
        }
    });

    $(document).on('click', '.ai-prompt-chip', function () {
        ask($(this).text());
    });

    var params = new URLSearchParams(window.location.search);
    var initialPrompt = params.get('prompt');
    if (initialPrompt) {
        ask(initialPrompt);
    }
})();
