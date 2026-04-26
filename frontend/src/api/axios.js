import axios from "axios";

const api = axios.create({
    baseURL: import.meta.env.VITE_API_URL,
});

api.interceptors.request.use((config) => {
    const token = localStorage.getItem("token");

    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }

    return config;
});

export const getContacts = (params) =>
    api.get("/contacts", { params });

export const getContactById = (id) =>
    api.get(`/contacts/${id}`);

export const createContact = (data) =>
    api.post("/contacts", data);

export const updateContact = (id, data) =>
    api.put(`/contacts/${id}`, data);

export const deleteContact = (id) =>
    api.delete(`/contacts/${id}`);

export const getPhonesByContact = (contactId) =>
    api.get(`/contacts/${contactId}/phones`);

export const addPhone = (contactId, data) =>
    api.post(`/contacts/${contactId}/phones`, data);

export const updatePhone = (phoneId, data) =>
    api.put(`/phones/${phoneId}`, data);

export const deletePhone = (phoneId) =>
    api.delete(`/phones/${phoneId}`);

export const getPhoneTypes = () =>
    api.get("/phone-types");

export const login = (username, password) =>
    api.post("/auth/login", { username, password });

export const register = (username, email, password) =>
    api.post("/auth/register", { username, email, password });

export const getUsers = () =>
    api.get("/admin/users");

export const blockUser = (id) =>
    api.put(`/admin/users/${id}/block`);

export const unblockUser = (id) =>
    api.put(`/admin/users/${id}/unblock`);

export const deleteUser = (id) =>
    api.delete(`/admin/users/${id}`);

export const exportContactsExcel = () =>
    api.get("/contacts/export/excel", {
        responseType: "blob",
    });

export default api;