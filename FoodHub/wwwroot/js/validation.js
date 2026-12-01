$.validator.addMethod("egphone", function (value, element) {
    if (this.optional(element)) return true;
    return /^01[0125]\d{8}$/.test(value.replace(/[\s-]/g, ""));
});

$.validator.unobtrusive.adapters.addBool("egphone");

const toLatin = value => (value ?? "").toString()
    .replace(/EGP|LE|ج\.م|جنيه/gi, "")
    .replace(/[٠-٩]/g, digit => digit.charCodeAt(0) - 0x0660)
    .replace(/[۰-۹]/g, digit => digit.charCodeAt(0) - 0x06F0)
    .replace(/٫/g, ".")
    .replace(/[,٬\s]/g, "");

["number", "range", "min", "max"].forEach(name => {
    const original = $.validator.methods[name];
    $.validator.methods[name] = function (value, element, param) {
        return original.call(this, toLatin(value), element, param);
    };
});
