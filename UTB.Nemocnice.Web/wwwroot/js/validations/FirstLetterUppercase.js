// Definice klientského validátoru pro FirstLetterUppercase
$.validator.addMethod("firstletteruppercase", function (value, element) {
    if (this.optional(element)) {
        return true;
    }

    if (value && value.length > 0) {
        var firstChar = value.charAt(0);
        return firstChar === firstChar.toUpperCase() && firstChar.toLowerCase() !== firstChar.toUpperCase();
    }
    return true;
});

$.validator.unobtrusive.adapters.addBool("firstletteruppercase");
