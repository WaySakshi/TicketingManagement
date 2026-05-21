
function valueMapper(options) {
    options.success([])
}

// Validation For Name Field
function validateTextField(options) {
    debugger;
    var input = $(options.selector);
    var value = input.val();
    var fieldName = options.fieldName;
    var errorSpan = $('[data-valmsg-for="' + fieldName + '"]');

    errorSpan.text("")
        .removeClass("field-validation-error")
        .addClass("field-validation-valid");

    if (options.required && (!value || value.trim() === "")) {
        errorSpan.text(options.messages.required);
        return false;
    }

    if (options.noTrim && value !== value.trim()) {
        errorSpan.text(options.messages.trim);
        return false;
    }

    if (options.minLength && value.length < options.minLength) {
        errorSpan.text(options.messages.minLength);
        return false;
    }

    if (options.maxLength && value.length > options.maxLength) {
        errorSpan.text(options.messages.maxLength);
        return false;
    }

    if (options.regex && !options.regex.test(value)) {
        errorSpan.text(options.messages.regex);
        return false;
    }

    return true;
}
