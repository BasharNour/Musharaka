/* Your Global Scripts */

(function () {
    if (!window.abp || !abp.ajax) {
        return;
    }

    abp.ajax.defaultErrorHandler = function (error) {
        var status = error && error.status;

        if (status === 401) {
            var returnUrl = window.location.pathname + window.location.search;
            window.location.href = '/Error/LoginRequired?returnUrl=' + encodeURIComponent(returnUrl);
            return;
        }

        if (status === 403) {
            window.location.href = '/Error/AccessDenied';
            return;
        }

        if (abp.ajax.showError) {
            abp.ajax.showError(error);
        }
    };
})();
