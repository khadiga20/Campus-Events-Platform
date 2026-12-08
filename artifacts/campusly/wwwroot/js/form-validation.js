
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("form").forEach(function (form) {
        const fields = form.querySelectorAll(
            "input:not([type=hidden]):not([type=submit]):not([type=button]), select, textarea"
        );

        fields.forEach(function (field) {
            field.addEventListener("blur", function () {
                validateField(field);
            });

            field.addEventListener("input", function () {
                if (field.dataset.touched === "true") {
                    validateField(field);
                }
            });

            field.addEventListener("change", function () {
                if (field.dataset.touched === "true") {
                    validateField(field);
                }
            });
        });

        form.addEventListener("submit", function (event) {
            if (event.submitter && event.submitter.formNoValidate) {
                return;
            }

            let firstInvalid = null;

            fields.forEach(function (field) {
                if (!validateField(field) && !firstInvalid) {
                    firstInvalid = field;
                }
            });

            if (firstInvalid) {
                event.preventDefault();
                firstInvalid.focus();
            }
        });
    });

    function validateField(field) {
        field.dataset.touched = "true";

        const value = field.value.trim();
        const data = field.dataset;
        const required = field.required || data.valRequired !== undefined;

        let message = "";

        if (required && !value) {
            message = data.valRequired || "This field is required.";
        } else if (value && field.type === "email" && !field.validity.valid) {
            message = data.valEmail || "Please enter a valid email address.";
        } else if (value && data.valRegexPattern) {
            try {
                if (!(new RegExp(data.valRegexPattern)).test(value)) {
                    message = data.valRegex || "The value format is invalid.";
                }
            } catch {
                message = "The value format is invalid.";
            }
        } else if (value && field.minLength > 0 && value.length < field.minLength) {
            message = data.valMinlength || `Enter at least ${field.minLength} characters.`;
        }

        const compareRule = data.valEqualtoOther;

        if (!message && value && compareRule) {
            const targetName = compareRule.replace("*.", "");
            const target = formField(field.form, targetName);

            if (target && value !== target.value) {
                message = data.valEqualto || "The values do not match.";
            }
        }

        const messageElement = Array.from(
            field.form.querySelectorAll("[data-valmsg-for]")
        ).find(function (element) {
            return element.dataset.valmsgFor === field.name;
        });

        if (messageElement) {
            messageElement.textContent = message;
            messageElement.classList.toggle("field-validation-error", !!message);
            messageElement.classList.toggle("field-validation-valid", !message);
        }

        field.classList.toggle("input-validation-error", !!message);
        field.classList.toggle("valid", !message && !!value);

        return !message;
    }

    function formField(form, name) {
        return Array.from(form.elements).find(function (element) {
            return element.name === name;
        });
    }
});
