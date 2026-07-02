(function () {
    var l = abp.localization.getResource('Musharaka');
    var $root = $('#CommunityChatRoot');
    if (!$root.length || !$root.data('channel-id')) {
        return;
    }

    var communityId = $root.data('community-id');
    var channelId = $root.data('channel-id');
    var canPost = String($root.data('can-post')).toLowerCase() === 'true';
    var canManage = String($root.data('can-manage')).toLowerCase() === 'true';
    var hubUrl = $root.data('hub-url');

    var chatService = musharaka.communities.communityChat;
    var connection = null;
    var messagesById = {};
    var pinnedById = {};
    var oldestLoadedId = null;
    var hasMore = false;
    var isLoading = false;
    var isNearBottom = true;
    var replyToMessageId = null;
    var pendingAttachments = [];
    var pendingAttachmentIds = [];
    var typingTimer = null;
    var lastTypingSent = 0;

    var $messageList = $('#CommunityChatMessageList');
    var $messagesPanel = $('#CommunityChatMessages');
    var $loadMore = $('#CommunityChatLoadMore');
    var $pinned = $('#CommunityChatPinned');
    var $pinnedList = $('#CommunityChatPinnedList');
    var $pinnedCount = $('#CommunityChatPinnedCount');
    var $typing = $('#CommunityChatTyping');
    var $pendingFiles = $('#CommunityChatPendingFiles');

    function guidEquals(a, b) {
        if (a == null || b == null) {
            return false;
        }
        return String(a).toLowerCase() === String(b).toLowerCase();
    }

    function boolValue(camelValue, pascalValue) {
        if (camelValue != null) {
            return !!camelValue;
        }
        if (pascalValue != null) {
            return !!pascalValue;
        }
        return false;
    }

    function resolveAttachmentUrl(attachment) {
        var url = attachment.downloadUrl || attachment.DownloadUrl;
        var attachmentId = attachment.id || attachment.Id;

        if (!url && attachmentId) {
            url = 'api/app/community-chat/attachments/' + attachmentId + '/download';
        }

        if (!url) {
            return '';
        }

        if (url.indexOf('http://') === 0 || url.indexOf('https://') === 0 || url.indexOf('//') === 0) {
            return url;
        }

        return abp.appPath + url.replace(/^\//, '');
    }

    function normalizeAttachment(attachment) {
        if (!attachment) {
            return attachment;
        }

        var normalized = {
            id: attachment.id || attachment.Id,
            fileName: attachment.fileName || attachment.FileName || '',
            contentType: attachment.contentType || attachment.ContentType || '',
            fileSize: attachment.fileSize != null ? attachment.fileSize : attachment.FileSize,
            kind: attachment.kind != null ? attachment.kind : attachment.Kind,
            downloadUrl: resolveAttachmentUrl(attachment),
            previewUrl: null
        };

        if (normalized.kind === 0) {
            normalized.previewUrl = normalized.downloadUrl;
        }

        return normalized;
    }

    function isOwnMessage(message) {
        var authorId = message.authorId || message.AuthorId || message.creatorId || message.CreatorId;
        return guidEquals(authorId, abp.currentUser.id);
    }

    function normalizeMessage(message) {
        if (!message) {
            return message;
        }

        var isDeleted = boolValue(message.isDeleted, message.IsDeleted);
        var own = isOwnMessage(message);
        var canEdit = boolValue(message.canEdit, message.CanEdit);
        var canDelete = boolValue(message.canDelete, message.CanDelete);
        var canPin = boolValue(message.canPin, message.CanPin);

        if (!isDeleted && (own || canManage)) {
            if (own) {
                canEdit = true;
                canDelete = true;
            }
            if (canManage) {
                canEdit = true;
                canDelete = true;
                canPin = true;
            }
        }

        return {
            id: message.id || message.Id,
            communityId: message.communityId || message.CommunityId,
            channelId: message.channelId || message.ChannelId,
            replyToMessageId: message.replyToMessageId || message.ReplyToMessageId,
            replyPreview: message.replyPreview || message.ReplyPreview,
            body: message.body || message.Body || '',
            isPinned: boolValue(message.isPinned, message.IsPinned),
            pinnedAt: message.pinnedAt || message.PinnedAt,
            isDeleted: isDeleted,
            isEdited: boolValue(message.isEdited, message.IsEdited),
            authorId: message.authorId || message.AuthorId || message.creatorId || message.CreatorId,
            authorName: message.authorName || message.AuthorName || '',
            authorInitial: message.authorInitial || message.AuthorInitial || '?',
            canEdit: canEdit,
            canDelete: canDelete,
            canPin: canPin,
            creationTime: message.creationTime || message.CreationTime,
            creatorId: message.creatorId || message.CreatorId,
            isOwn: own,
            attachments: (message.attachments || message.Attachments || []).map(normalizeAttachment)
        };
    }

    function escapeHtml(value) {
        return $('<div/>').text(value || '').html();
    }

    function formatDateTime(value) {
        if (!value) {
            return '';
        }
        var date = new Date(value);
        return date.toLocaleString();
    }

    function formatFileSize(bytes) {
        if (!bytes) {
            return '';
        }
        if (bytes < 1024) {
            return bytes + ' B';
        }
        if (bytes < 1024 * 1024) {
            return (bytes / 1024).toFixed(1) + ' KB';
        }
        return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
    }

    function fileIcon(kind) {
        switch (kind) {
            case 0: return 'fa-file-image';
            case 1: return 'fa-file-pdf';
            case 2: return 'fa-file-word';
            case 3: return 'fa-file-powerpoint';
            case 4: return 'fa-file-archive';
            default: return 'fa-file';
        }
    }

    function renderAttachments(attachments) {
        if (!attachments || !attachments.length) {
            return '';
        }

        return attachments.map(function (attachment) {
            if (attachment.kind === 0 && attachment.previewUrl) {
                return '<div class="mk-chat-attachments">' +
                    '<a href="' + escapeHtml(attachment.downloadUrl) + '" target="_blank" rel="noopener">' +
                    '<img class="mk-chat-image-preview" src="' + escapeHtml(attachment.previewUrl) + '" alt="' + escapeHtml(attachment.fileName) + '" />' +
                    '</a></div>';
            }

            return '<div class="mk-chat-file-card">' +
                '<i class="fa ' + fileIcon(attachment.kind) + '"></i>' +
                '<div class="flex-grow-1">' +
                '<div class="fw-semibold small">' + escapeHtml(attachment.fileName) + '</div>' +
                '<div class="text-muted small">' + formatFileSize(attachment.fileSize) + '</div>' +
                '</div>' +
                '<a class="btn btn-sm btn-outline-primary" href="' + escapeHtml(attachment.downloadUrl) + '" target="_blank" rel="noopener">' + l('Download') + '</a>' +
                '</div>';
        }).join('');
    }

    function renderMessageActions(message) {
        var actions = [];
        if (canPost) {
            actions.push('<button type="button" class="btn btn-link reply-message-button" data-message-id="' + message.id + '">' + l('Reply') + '</button>');
        }
        if (message.canEdit) {
            actions.push('<button type="button" class="btn btn-link edit-message-button" data-message-id="' + message.id + '">' + l('Edit') + '</button>');
        }
        if (message.canDelete) {
            actions.push('<button type="button" class="btn btn-link text-danger delete-message-button" data-message-id="' + message.id + '">' + l('Delete') + '</button>');
        }
        if (message.canPin) {
            actions.push('<button type="button" class="btn btn-link pin-message-button" data-message-id="' + message.id + '" data-is-pinned="' + message.isPinned + '">' +
                (message.isPinned ? l('Unpin') : l('Pin')) + '</button>');
        }
        return actions.length ? '<div class="mk-chat-actions' + (message.isOwn ? ' mk-chat-actions-own' : '') + '">' + actions.join('') + '</div>' : '';
    }

    function renderMessage(message) {
        var replyHtml = '';
        if (message.replyPreview) {
            replyHtml = '<div class="mk-chat-reply-preview">' +
                '<strong>' + escapeHtml(message.replyPreview.authorName) + '</strong>: ' +
                escapeHtml(message.replyPreview.bodySnippet) +
                '</div>';
        }

        var pinnedBadge = message.isPinned ? '<span class="mk-chat-pinned-badge badge bg-warning text-dark"><i class="fa fa-thumbtack"></i> ' + l('Pinned') + '</span>' : '';
        var edited = message.isEdited ? '<span class="mk-chat-edited">(' + l('Edited') + ')</span>' : '';

        return '<article class="mk-chat-message' + (message.isOwn ? ' mk-chat-message-own' : '') + '" data-message-id="' + message.id + '">' +
            '<div class="mk-chat-avatar">' + escapeHtml(message.authorInitial || '?') + '</div>' +
            '<div class="mk-chat-message-body">' +
            '<div class="mk-chat-meta">' +
            '<span class="mk-chat-author">' + escapeHtml(message.authorName) + '</span>' +
            '<span class="mk-chat-time">' + formatDateTime(message.creationTime) + '</span>' +
            pinnedBadge +
            edited +
            '</div>' +
            replyHtml +
            '<div class="mk-chat-bubble">' +
            '<div class="mk-chat-text">' + escapeHtml(message.body) + '</div>' +
            renderAttachments(message.attachments) +
            '</div>' +
            renderMessageActions(message) +
            '</div>' +
            '</article>';
    }

    function upsertMessage(message) {
        message = normalizeMessage(message);
        messagesById[message.id] = message;
        if (message.isPinned) {
            pinnedById[message.id] = message;
        } else {
            delete pinnedById[message.id];
        }
    }

    function renderAllMessages() {
        var items = Object.keys(messagesById)
            .map(function (key) { return messagesById[key]; })
            .filter(function (m) { return !m.isPinned; })
            .sort(function (a, b) { return new Date(a.creationTime) - new Date(b.creationTime); });

        $messageList.html(items.map(renderMessage).join(''));
        renderPinned();
    }

    function renderPinned() {
        var pinned = Object.keys(pinnedById)
            .map(function (key) { return pinnedById[key]; })
            .sort(function (a, b) { return new Date(b.pinnedAt || b.creationTime) - new Date(a.pinnedAt || a.creationTime); });

        if (!pinned.length) {
            $pinned.addClass('d-none');
            return;
        }

        $pinned.removeClass('d-none');
        $pinnedCount.text(pinned.length);
        $pinnedList.html(pinned.map(renderMessage).join(''));
    }

    function scrollToBottom(force) {
        if (!force && !isNearBottom) {
            return;
        }
        $messagesPanel.scrollTop($messagesPanel[0].scrollHeight);
    }

    function updateScrollState() {
        var element = $messagesPanel[0];
        isNearBottom = element.scrollHeight - element.scrollTop - element.clientHeight < 80;
    }

    function loadMessages(beforeMessageId) {
        if (isLoading) {
            return;
        }

        isLoading = true;
        var previousHeight = $messagesPanel[0].scrollHeight;

        chatService.getMessages({
            channelId: channelId,
            beforeMessageId: beforeMessageId || null,
            maxResultCount: 50
        }).then(function (result) {
            hasMore = !!result.hasMore;
            $loadMore.toggleClass('d-none', !hasMore);

            (result.pinnedMessages || []).forEach(function (message) {
                upsertMessage(message);
            });

            var batch = (result.items || []).slice();
            if (beforeMessageId) {
                batch.forEach(function (message) {
                    upsertMessage(message);
                });
            } else {
                messagesById = {};
                pinnedById = {};
                (result.pinnedMessages || []).forEach(upsertMessage);
                batch.forEach(upsertMessage);
            }

            var sorted = batch.sort(function (a, b) { return new Date(a.creationTime) - new Date(b.creationTime); });
            if (sorted.length) {
                oldestLoadedId = sorted[0].id;
            }

            renderAllMessages();

            if (beforeMessageId) {
                $messagesPanel.scrollTop($messagesPanel[0].scrollHeight - previousHeight);
            } else {
                scrollToBottom(true);
            }
        }).always(function () {
            isLoading = false;
        });
    }

    function connectHub() {
        connection = new signalR.HubConnectionBuilder()
            .withUrl(abp.appPath + hubUrl.replace(/^\//, ''))
            .withAutomaticReconnect()
            .build();

        connection.on('MessageReceived', function (message) {
            upsertMessage(message);
            renderAllMessages();
            scrollToBottom(false);
        });

        connection.on('MessageUpdated', function (message) {
            upsertMessage(message);
            renderAllMessages();
        });

        connection.on('MessageDeleted', function (payload) {
            delete messagesById[payload.messageId];
            delete pinnedById[payload.messageId];
            renderAllMessages();
        });

        connection.on('PinnedChanged', function (message) {
            upsertMessage(message);
            renderAllMessages();
        });

        connection.on('UserTyping', function (payload) {
            if (payload.userId === abp.currentUser.id) {
                return;
            }
            $typing.removeClass('d-none').text(payload.userName + ' ' + l('IsTyping'));
            clearTimeout(typingTimer);
            typingTimer = setTimeout(function () {
                $typing.addClass('d-none').text('');
            }, 2500);
        });

        connection.start().then(function () {
            return connection.invoke('JoinChannel', channelId);
        }).catch(function (error) {
            console.error('Community chat hub connection failed', error);
        });
    }

    function sendTypingIndicator() {
        if (!canPost || !connection) {
            return;
        }
        var now = Date.now();
        if (now - lastTypingSent < 1500) {
            return;
        }
        lastTypingSent = now;
        connection.invoke('SendTyping', channelId).catch(function () { });
    }

    function clearReply() {
        replyToMessageId = null;
        $('#CommunityChatReplyBar').addClass('d-none');
    }

    function setReply(messageId) {
        var message = messagesById[messageId];
        if (!message) {
            return;
        }
        replyToMessageId = messageId;
        $('#CommunityChatReplyAuthor').text(message.authorName);
        $('#CommunityChatReplyBar').removeClass('d-none');
        $('#CommunityChatInput').focus();
    }

    function renderPendingFiles() {
        if (!pendingAttachments.length) {
            $pendingFiles.addClass('d-none').empty();
            return;
        }

        $pendingFiles.removeClass('d-none').html(
            pendingAttachments.map(function (item) {
                return '<span class="mk-chat-pending-file"><i class="fa fa-paperclip"></i> ' + escapeHtml(item.fileName) +
                    ' <button type="button" class="btn btn-sm btn-link remove-pending-file" data-attachment-id="' + item.id + '">&times;</button></span>';
            }).join('')
        );
    }

    function uploadFiles(files) {
        var uploads = Array.prototype.map.call(files, function (file) {
            var formData = new FormData();
            formData.append('File', file);
            formData.append('CommunityId', communityId);
            formData.append('ChannelId', channelId);

            return abp.ajax({
                url: abp.appPath + 'api/app/community-chat/upload-attachment',
                type: 'POST',
                enctype: 'multipart/form-data',
                processData: false,
                contentType: false,
                data: formData
            }).then(function (result) {
                pendingAttachments.push({ id: result.id, fileName: result.fileName });
                pendingAttachmentIds.push(result.id);
            }).catch(function (error) {
                abp.notify.error(error.message || 'Failed to upload attachment.');
                throw error;
            });
        });

        return Promise.all(uploads).then(function () {
            renderPendingFiles();
        });
    }

    function sendMessage() {
        var body = ($('#CommunityChatInput').val() || '').trim();
        if (!body && !pendingAttachmentIds.length) {
            return;
        }

        chatService.sendMessage({
            communityId: communityId,
            channelId: channelId,
            body: body,
            replyToMessageId: replyToMessageId,
            attachmentIds: pendingAttachmentIds.slice()
        }).then(function (message) {
            upsertMessage(message);
            renderAllMessages();
            scrollToBottom(true);
            $('#CommunityChatInput').val('');
            pendingAttachments = [];
            pendingAttachmentIds = [];
            renderPendingFiles();
            clearReply();
        });
    }

    $('#CommunityChatSendButton').on('click', sendMessage);

    $('#CommunityChatInput').on('keydown', function (e) {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    }).on('input', sendTypingIndicator);

    $('#CommunityChatCancelReply').on('click', clearReply);

    $('#CommunityChatFileInput').on('change', function () {
        if (!this.files || !this.files.length) {
            return;
        }
        uploadFiles(this.files).finally(function () {
            $('#CommunityChatFileInput').val('');
        });
    });

    $pendingFiles.on('click', '.remove-pending-file', function () {
        var attachmentId = $(this).data('attachment-id');
        pendingAttachmentIds = pendingAttachmentIds.filter(function (id) { return id !== attachmentId; });
        pendingAttachments = pendingAttachments.filter(function (item) { return item.id !== attachmentId; });
        renderPendingFiles();
    });

    $('#CommunityChatLoadMoreButton').on('click', function () {
        if (oldestLoadedId) {
            loadMessages(oldestLoadedId);
        }
    });

    $messagesPanel.on('scroll', function () {
        updateScrollState();
        if ($messagesPanel.scrollTop() < 40 && hasMore && !isLoading && oldestLoadedId) {
            loadMessages(oldestLoadedId);
        }
    });

    $('#CommunityChatPinnedToggle').on('click', function () {
        $pinnedList.toggleClass('d-none');
    });

    $messageList.on('click', '.reply-message-button', function () {
        setReply($(this).data('message-id'));
    });

    $messageList.on('click', '.edit-message-button', function () {
        var message = messagesById[$(this).data('message-id')];
        if (!message) {
            return;
        }
        var updatedBody = window.prompt(l('EditMessagePrompt'), message.body);
        if (updatedBody == null) {
            return;
        }
        chatService.editMessage(message.id, { body: updatedBody.trim() }).then(function (updated) {
            upsertMessage(updated);
            renderAllMessages();
        });
    });

    $messageList.on('click', '.delete-message-button', function () {
        var messageId = $(this).data('message-id');
        abp.message.confirm(l('AreYouSureToDelete')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }
            chatService.deleteMessage(messageId).then(function () {
                delete messagesById[messageId];
                delete pinnedById[messageId];
                renderAllMessages();
            });
        });
    });

    $messageList.on('click', '.pin-message-button', function () {
        var messageId = $(this).data('message-id');
        var isPinned = String($(this).data('is-pinned')).toLowerCase() === 'true';
        var request = isPinned ? chatService.unpinMessage(messageId) : chatService.pinMessage(messageId);
        request.then(function (updated) {
            upsertMessage(updated);
            renderAllMessages();
        });
    });

    $pinnedList.on('click', '.reply-message-button', function () {
        setReply($(this).data('message-id'));
    });

    $pinnedList.on('click', '.edit-message-button', function () {
        var message = messagesById[$(this).data('message-id')];
        if (!message) {
            return;
        }
        var updatedBody = window.prompt(l('EditMessagePrompt'), message.body);
        if (updatedBody == null) {
            return;
        }
        chatService.editMessage(message.id, { body: updatedBody.trim() }).then(function (updated) {
            upsertMessage(updated);
            renderAllMessages();
        });
    });

    $pinnedList.on('click', '.delete-message-button', function () {
        var messageId = $(this).data('message-id');
        abp.message.confirm(l('AreYouSureToDelete')).then(function (confirmed) {
            if (!confirmed) {
                return;
            }
            chatService.deleteMessage(messageId).then(function () {
                delete messagesById[messageId];
                delete pinnedById[messageId];
                renderAllMessages();
            });
        });
    });

    $pinnedList.on('click', '.pin-message-button', function () {
        var messageId = $(this).data('message-id');
        var isPinned = String($(this).data('is-pinned')).toLowerCase() === 'true';
        var request = isPinned ? chatService.unpinMessage(messageId) : chatService.pinMessage(messageId);
        request.then(function (updated) {
            upsertMessage(updated);
            renderAllMessages();
        });
    });

    loadMessages(null);
    connectHub();
})();
