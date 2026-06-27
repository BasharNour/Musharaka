(function () {
    const workspace = document.querySelector('.mk-account-workspace');
    if (!workspace) {
        return;
    }

    const tabs = workspace.querySelectorAll('.mk-account-tab');
    const panels = workspace.querySelectorAll('.mk-account-panel');
    const switchButtons = workspace.querySelectorAll('[data-switch-tab]');

    const validTabs = new Set(["overview", "badges", "account", "security"]);

    const activateTab = (tabName, updateUrl) => {
        const tab = validTabs.has(tabName) ? tabName : "overview";
        tabs.forEach((tabEl) => {
            const isActive = tabEl.dataset.tab === tab;
            tabEl.classList.toggle("is-active", isActive);
            tabEl.setAttribute("aria-selected", isActive ? "true" : "false");
        });

        panels.forEach((panel) => {
            panel.classList.toggle("is-active", panel.dataset.panel === tab);
        });

        if (updateUrl) {
            const url = new URL(window.location.href);
            url.searchParams.set("tab", tab);
            window.history.replaceState({}, "", url);
        }

        if (tab === "security" && window.musharakaPassword) {
            const securityPanel = workspace.querySelector('[data-panel="security"]');
            const form = securityPanel && securityPanel.querySelector("[data-mk-password-form]");
            if (form) {
                window.musharakaPassword.initForm(form);
            }
        }
    };

    tabs.forEach((tab) => {
        tab.addEventListener('click', () => activateTab(tab.dataset.tab, true));
    });

    switchButtons.forEach((button) => {
        button.addEventListener('click', () => activateTab(button.dataset.switchTab, true));
    });

    const initialTab = workspace.dataset.activeTab || 'overview';
    activateTab(initialTab, false);
})();
