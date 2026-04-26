import { useEffect, useState } from "react";
import {
    Container,
    TextField,
    Button,
    Typography,
    Box,
    MenuItem
} from "@mui/material";
import { useNavigate, useParams } from "react-router-dom";
import Layout from "../components/Layout";
import {
    createContact,
    updateContact,
    getContactById,
    getPhoneTypes,
    getPhonesByContact,
    addPhone,
    updatePhone
} from "../api/axios";
import { getPhoneTypeLabelByName } from "../utils/phoneUtils";
import { useNotification } from "../components/notificationContext";
import { getErrorMessage } from "../utils/errorUtils";

function ContactFormPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const { showSuccess, showError } = useNotification();

    const [form, setForm] = useState({
        firstName: "",
        lastName: "",
        middleName: "",
        email: ""
    });

    const [phones, setPhones] = useState([{ number: "", phoneTypeId: "" }]);
    const [types, setTypes] = useState([]);

    useEffect(() => {
        const loadData = async () => {
            try {
                const typesRes = await getPhoneTypes();
                setTypes(typesRes.data);

                if (id) {
                    const contactRes = await getContactById(id);

                    setForm({
                        firstName: contactRes.data.firstName || "",
                        lastName: contactRes.data.lastName || "",
                        middleName: contactRes.data.middleName || "",
                        email: contactRes.data.email || ""
                    });

                    const phonesRes = await getPhonesByContact(id);
                    const loadedPhones = phonesRes.data.items || phonesRes.data || [];

                    if (loadedPhones.length > 0) {
                        setPhones(
                            loadedPhones.map((phone) => ({
                                id: phone.id,
                                number: phone.number || "",
                                phoneTypeId: phone.phoneTypeId || ""
                            }))
                        );
                    } else {
                        setPhones([{ number: "", phoneTypeId: "" }]);
                    }
                }
            } catch (error) {
                showError(getErrorMessage(error));
            }
        };

        loadData();
    }, [id, showError]);

    const handlePhoneChange = (index, field, value) => {
        const copy = [...phones];
        copy[index][field] = value;
        setPhones(copy);
    };

    const addPhoneField = () => {
        setPhones([...phones, { number: "", phoneTypeId: "" }]);
    };

    const submit = async () => {
        try {
            let res;

            if (id) {
                await updateContact(id, form);
                res = { data: { id } };
            } else {
                res = await createContact(form);
            }

            const contactId = res.data.id;

            for (const p of phones) {
                if (!p.number || !p.phoneTypeId) continue;

                const digits = p.number.replace(/\D/g, "");

                if (digits.length < 7 || digits.length > 12) {
                    showError("Номер телефона должен содержать от 7 до 12 цифр");
                    return;
                }

                if (p.id) {
                    await updatePhone(p.id, {
                        number: p.number,
                        phoneTypeId: p.phoneTypeId
                    });
                } else {
                    await addPhone(contactId, {
                        number: p.number,
                        phoneTypeId: p.phoneTypeId
                    });
                }
            }

            showSuccess(id ? "Контакт обновлён" : "Контакт создан");
            navigate("/contacts");
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    return (
        <Layout>
            <Container sx={{ mt: 4 }}>
                <Typography variant="h4">
                    {id ? "Редактировать контакт" : "Создать контакт"}
                </Typography>

                <TextField
                    label="Имя"
                    fullWidth
                    sx={{ mt: 2 }}
                    value={form.firstName}
                    onChange={(e) => setForm({ ...form, firstName: e.target.value })}
                />

                <TextField
                    label="Фамилия"
                    fullWidth
                    sx={{ mt: 2 }}
                    value={form.lastName}
                    onChange={(e) => setForm({ ...form, lastName: e.target.value })}
                />

                <TextField
                    label="Отчество"
                    fullWidth
                    sx={{ mt: 2 }}
                    value={form.middleName}
                    onChange={(e) => setForm({ ...form, middleName: e.target.value })}
                />

                <TextField
                    label="Email"
                    fullWidth
                    sx={{ mt: 2 }}
                    value={form.email}
                    onChange={(e) => setForm({ ...form, email: e.target.value })}
                />

                <Typography mt={3}>Телефоны</Typography>

                {phones.map((p, i) => {
                    const digits = p.number.replace(/\D/g, "");
                    const phoneError =
                        p.number && (digits.length < 7 || digits.length > 12);

                    return (
                        <Box key={p.id || i} sx={{ display: "flex", gap: 1, mt: 1 }}>
                            <TextField
                                placeholder="Номер"
                                value={p.number}
                                inputProps={{ maxLength: 12 }}
                                error={!!phoneError}
                                helperText={phoneError ? "От 7 до 12 цифр" : "Только цифры"}
                                onChange={(e) => {
                                    let value = e.target.value.replace(/\D/g, "");
                                    if (value.length > 12) value = value.slice(0, 12);
                                    handlePhoneChange(i, "number", value);
                                }}
                            />

                            <TextField
                                select
                                value={p.phoneTypeId}
                                onChange={(e) =>
                                    handlePhoneChange(i, "phoneTypeId", Number(e.target.value))
                                }
                                sx={{ minWidth: 180 }}
                            >
                                {types.map((t) => (
                                    <MenuItem key={t.id} value={t.id}>
                                        {getPhoneTypeLabelByName(t.name)}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Box>
                    );
                })}

                <Button sx={{ mt: 2 }} onClick={addPhoneField}>
                    + телефон
                </Button>

                <Box mt={2} sx={{ display: "flex", gap: 1 }}>
                    <Button variant="contained" onClick={submit}>
                        Сохранить
                    </Button>

                    <Button onClick={() => navigate("/contacts")}>
                        Назад
                    </Button>
                </Box>
            </Container>
        </Layout>
    );
}

export default ContactFormPage;