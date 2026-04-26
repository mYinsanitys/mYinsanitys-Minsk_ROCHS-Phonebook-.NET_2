export const getErrorMessage = (error) => {
    if (error.response?.data?.error) {
        return error.response.data.error;
    }

    if (error.response?.data?.message) {
        return error.response.data.message;
    }

    if (error.response?.data?.errors) {
        const errors = error.response.data.errors;

        const firstKey = Object.keys(errors)[0];

        if (firstKey && errors[firstKey]?.length > 0) {
            return errors[firstKey][0];
        }
    }

    if (error.message) {
        return error.message;
    }

    return "Error";
};