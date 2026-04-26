import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { Container, Typography, Paper, Button } from "@mui/material";
import Layout from "../components/Layout";
import { getPhonesByContact } from "../api/axios";

function ContactDetailsPage() {
    const { id } = useParams();
    const [phones, setPhones] = useState([]);
    const navigate = useNavigate();
    const role = localStorage.getItem("role");

    const formatPhone = (value) => {
        const digits = value.replace(/\D/g, "");

        if (digits.length < 12) return value;

        return `+${digits.slice(0, 3)}-(${digits.slice(3, 5)})-${digits.slice(5, 8)}-${digits.slice(8, 10)}-${digits.slice(10, 12)}`;
    };

    useEffect(() => {
        getPhonesByContact(id).then(res => setPhones(res.data));
    }, [id]);

    return (
        <Layout>
            <Container sx={{ mt: 4 }}>
                <Paper sx={{ p: 3 }}>
                    <Typography variant="h5">Телефоны</Typography>

                    {phones.map(p => (
                        <Typography key={p.id}>
                            {formatPhone(p.number)}
                        </Typography>
                    ))}

                    <Button onClick={() => navigate("/contacts")}>Назад</Button>

                    {role === "ADMIN" && (
                        <Button onClick={() => navigate(`/contact/edit/${id}`)}>
                            Редактировать
                        </Button>
                    )}
                </Paper>
            </Container>
        </Layout>
    );
}

export default ContactDetailsPage;