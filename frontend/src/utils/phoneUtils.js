export const PHONE_TYPE_LABELS = {
    WORK: "Рабочий",
    MOBILE: "Личный",
    HOME: "Домашний",
};

export const formatPhone = (value) => {
    if (!value) return "";

    const digits = value.replace(/\D/g, "");

    if (digits.length === 12) {
        return `+${digits.slice(0, 3)}-(${digits.slice(3, 5)})-${digits.slice(5, 8)}-${digits.slice(8, 10)}-${digits.slice(10, 12)}`;
    }

    if (digits.length === 7) {
        return `${digits.slice(0, 3)}-${digits.slice(3, 5)}-${digits.slice(5, 8)}${digits.slice(8, 10)}`;
    }

    return value;
};

export const getPhoneTypeLabel = (phone) => {
    if (!phone) return "";

    const code =
        phone.phoneTypeCode ||
        phone.phoneType?.name ||
        phone.phoneTypeName ||
        phone.phoneType;

    return PHONE_TYPE_LABELS[code] || code || "";
};

export const getPhoneTypeLabelByName = (name) => {
    return PHONE_TYPE_LABELS[name] || name || "";
};