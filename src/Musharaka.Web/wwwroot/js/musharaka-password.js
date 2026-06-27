(function (global) {
    "use strict";

    const DEFAULT_POLICY = {
        requiredLength: 8,
        requireDigit: true,
        requireUppercase: true,
        requireLowercase: true,
        requireNonAlphanumeric: true,
        requiredUniqueChars: 1
    };

    const RULE_ORDER = ["length", "upper", "lower", "digit", "special", "unique"];

    function normalizePolicy(raw) {
        if (!raw || typeof raw !== "object") {
            return { ...DEFAULT_POLICY };
        }

        return {
            requiredLength: raw.requiredLength ?? raw.RequiredLength ?? DEFAULT_POLICY.requiredLength,
            requireDigit: raw.requireDigit ?? raw.RequireDigit ?? DEFAULT_POLICY.requireDigit,
            requireUppercase: raw.requireUppercase ?? raw.RequireUppercase ?? DEFAULT_POLICY.requireUppercase,
            requireLowercase: raw.requireLowercase ?? raw.RequireLowercase ?? DEFAULT_POLICY.requireLowercase,
            requireNonAlphanumeric:
                raw.requireNonAlphanumeric ??
                raw.RequireNonAlphanumeric ??
                DEFAULT_POLICY.requireNonAlphanumeric,
            requiredUniqueChars:
                raw.requiredUniqueChars ?? raw.RequiredUniqueChars ?? DEFAULT_POLICY.requiredUniqueChars
        };
    }

    function readPolicy(root) {
        const script = (root || document).querySelector("[data-mk-password-policy-json]");
        if (!script) {
            return { ...DEFAULT_POLICY };
        }

        try {
            return normalizePolicy(JSON.parse(script.textContent));
        } catch {
            return { ...DEFAULT_POLICY };
        }
    }

    function evaluateRules(password, policy) {
        const value = password || "";
        return {
            length: value.length >= policy.requiredLength,
            upper: !policy.requireUppercase || /[A-Z]/.test(value),
            lower: !policy.requireLowercase || /[a-z]/.test(value),
            digit: !policy.requireDigit || /\d/.test(value),
            special: !policy.requireNonAlphanumeric || /[^A-Za-z0-9]/.test(value),
            unique:
                !policy.requiredUniqueChars ||
                new Set(value.split("")).size >= policy.requiredUniqueChars
        };
    }

    function isValid(password, policy) {
        const rules = evaluateRules(password, policy);
        return Object.values(rules).every(Boolean);
    }

    function getFirstFailedRule(rules) {
        return RULE_ORDER.find((rule) => rules[rule] === false) || null;
    }

    function strength(password, policy) {
        if (!password) {
            return { level: "none", score: 0 };
        }

        const rules = evaluateRules(password, policy);
        const score = Object.values(rules).filter(Boolean).length;

        if (score <= 2) {
            return { level: "weak", score };
        }

        if (score <= 4) {
            return { level: "medium", score };
        }

        return { level: "strong", score };
    }

    function updateRequirementsList(container, rules) {
        container.querySelectorAll("[data-mk-password-rule]").forEach((item) => {
            const rule = item.getAttribute("data-mk-password-rule");
            const met = rules[rule];
            item.classList.toggle("is-met", !!met);
            item.classList.toggle("is-unmet", !met && rule !== "unique");
            const icon = item.querySelector("i");
            if (icon) {
                icon.className = met ? "fa fa-check-circle" : "fa fa-circle";
            }
        });
    }

    function updatePasswordErrorMessage(requirements, rules, errorEl, password) {
        if (!errorEl || !requirements) {
            return;
        }

        if (!password) {
            errorEl.textContent = "";
            errorEl.classList.remove("is-visible");
            return;
        }

        const failedRule = getFirstFailedRule(rules);
        if (!failedRule) {
            errorEl.textContent = "";
            errorEl.classList.remove("is-visible");
            return;
        }

        const ruleItem = requirements.querySelector(`[data-mk-password-rule="${failedRule}"]`);
        const message =
            ruleItem?.dataset.mkPasswordErrorMessage ||
            ruleItem?.textContent?.trim() ||
            "Password does not meet requirements.";

        errorEl.textContent = message;
        errorEl.classList.add("is-visible");
    }

    function updateStrengthMeter(meter, strengthResult) {
        if (!meter) {
            return;
        }

        const label = meter.querySelector("[data-mk-password-strength-label]");
        const fill = meter.querySelector("[data-mk-password-strength-fill]");

        meter.dataset.strength = strengthResult.level;

        if (label) {
            const labels = {
                none: label.dataset.passwordStrengthNone,
                weak: label.dataset.passwordStrengthWeak,
                medium: label.dataset.passwordStrengthMedium,
                strong: label.dataset.passwordStrengthStrong
            };
            label.textContent = labels[strengthResult.level] || "";
        }

        if (fill) {
            const width =
                strengthResult.level === "weak"
                    ? "33%"
                    : strengthResult.level === "medium"
                      ? "66%"
                      : strengthResult.level === "strong"
                        ? "100%"
                        : "0%";
            fill.style.width = width;
        }
    }

    function updateConfirmMessage(confirmInput, password, messageEl) {
        if (!confirmInput || !messageEl) {
            return;
        }

        messageEl.classList.remove("is-valid-text", "is-invalid-text");

        if (!confirmInput.value) {
            messageEl.textContent = "";
            return;
        }

        if (confirmInput.value !== password) {
            messageEl.textContent = messageEl.dataset.mismatchText || "Passwords do not match.";
            messageEl.classList.add("is-invalid-text");
            return;
        }

        messageEl.textContent = messageEl.dataset.matchText || "Passwords match.";
        messageEl.classList.add("is-valid-text");
    }

    function isRegisterFormReady(form) {
        if (!form.hasAttribute("data-mk-register-form")) {
            return true;
        }

        const userName = form.querySelector('[name="Input.UserName"]');
        const email = form.querySelector('[name="Input.EmailAddress"]');
        const userNameValue = userName?.value?.trim() || "";
        const emailValue = email?.value?.trim() || "";

        if (!userNameValue || !emailValue) {
            return false;
        }

        return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(emailValue);
    }

    function setSubmitEnabled(form, enabled) {
        const submit = form.querySelector("[type='submit']");
        if (submit) {
            submit.disabled = !enabled;
        }
    }

    function initPasswordToggle(scope) {
        scope.querySelectorAll("[data-mk-password-toggle]").forEach((button) => {
            if (button.dataset.mkToggleInitialized === "true") {
                return;
            }

            button.dataset.mkToggleInitialized = "true";

            const group = button.closest(".mk-password-input-group");
            const input = group?.querySelector(
                "[data-mk-password-input], [data-mk-password-confirm], input[type='password'], input[type='text']"
            );
            const icon = button.querySelector("i");

            if (!input) {
                return;
            }

            button.addEventListener("click", () => {
                const revealing = input.type === "password";
                input.type = revealing ? "text" : "password";
                if (icon) {
                    icon.className = revealing ? "fa fa-eye" : "fa fa-eye-slash";
                }
                button.setAttribute("aria-pressed", revealing ? "true" : "false");
                button.setAttribute(
                    "aria-label",
                    revealing
                        ? button.dataset.labelHide || "Hide password"
                        : button.dataset.labelShow || "Show password"
                );
            });
        });
    }

    function bindInputRefresh(input, refresh) {
        if (!input) {
            return;
        }

        ["input", "change", "keyup", "paste"].forEach((eventName) => {
            input.addEventListener(eventName, refresh);
        });
    }

    function initForm(form) {
        if (!form) {
            return;
        }

        initPasswordToggle(form);

        if (form.dataset.mkPasswordInitialized === "true") {
            return;
        }

        form.dataset.mkPasswordInitialized = "true";

        const policy = readPolicy(form);
        const passwordInput = form.querySelector("[data-mk-password-input]");
        const confirmInput = form.querySelector("[data-mk-password-confirm]");
        const requirements = form.querySelector("[data-mk-password-requirements]");
        const strengthMeter = form.querySelector("[data-mk-password-strength]");
        const confirmMessage = form.querySelector("[data-mk-password-confirm-message]");
        const passwordError = form.querySelector("[data-mk-password-error]");

        if (!passwordInput) {
            return;
        }

        const refresh = () => {
            const password = passwordInput.value;
            const rules = evaluateRules(password, policy);
            const validPassword = isValid(password, policy);
            const confirmOk = !confirmInput || confirmInput.value === password;
            const confirmFilled = !confirmInput || confirmInput.value.length > 0;
            const registerReady = isRegisterFormReady(form);

            if (requirements) {
                updateRequirementsList(requirements, rules);
            }

            updatePasswordErrorMessage(requirements, rules, passwordError, password);
            updateStrengthMeter(strengthMeter, strength(password, policy));
            updateConfirmMessage(confirmInput, password, confirmMessage);

            const canSubmit =
                registerReady &&
                validPassword &&
                (!confirmInput || (confirmFilled && confirmOk));

            setSubmitEnabled(form, canSubmit);

            passwordInput.classList.toggle("is-invalid", password.length > 0 && !validPassword);
            if (confirmInput) {
                confirmInput.classList.toggle(
                    "is-invalid",
                    confirmInput.value.length > 0 && !confirmOk
                );
            }
        };

        bindInputRefresh(passwordInput, refresh);
        bindInputRefresh(confirmInput, refresh);

        if (form.hasAttribute("data-mk-register-form")) {
            bindInputRefresh(form.querySelector('[name="Input.UserName"]'), refresh);
            bindInputRefresh(form.querySelector('[name="Input.EmailAddress"]'), refresh);
        }

        form.addEventListener("submit", (event) => {
            refresh();
            const password = passwordInput.value;
            if (!isRegisterFormReady(form) || !isValid(password, policy)) {
                event.preventDefault();
                return;
            }

            if (confirmInput && confirmInput.value !== password) {
                event.preventDefault();
            }
        });

        refresh();

        // Handle browser autofill that may not fire input immediately.
        window.setTimeout(refresh, 100);
        window.setTimeout(refresh, 500);
    }

    function initAll(root) {
        (root || document).querySelectorAll("[data-mk-password-form]").forEach(initForm);
    }

    global.musharakaPassword = {
        readPolicy,
        normalizePolicy,
        evaluateRules,
        isValid,
        strength,
        initAll,
        initForm,
        initPasswordToggle
    };

    function boot() {
        initPasswordToggle(document);
        initAll();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", boot);
    } else {
        boot();
    }
})(window);
