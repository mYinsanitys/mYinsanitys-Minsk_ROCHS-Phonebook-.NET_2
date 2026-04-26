import { useEffect, useState } from "react";
import {
    Container,
    Typography,
    TextField,
    Button,
    Paper,
    List,
    ListItem,
    ListItemText,
    Box,
    Pagination
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import Layout from "../components/Layout";
import ContactDrawer from "../components/ContactDrawer";
import { getContacts, deleteContact } from "../api/axios";
import { useNotification } from "../components/notificationContext";
import { getErrorMessage } from "../utils/errorUtils";
import "../App.css";

function ContactsPage() {
    const [contacts, setContacts] = useState([]);
    const [search, setSearch] = useState("");
    const [debouncedSearch, setDebouncedSearch] = useState("");
    const [pageNumber, setPageNumber] = useState(1);
    const [pageSize] = useState(10);
    const [totalPages, setTotalPages] = useState(1);

    const [selected, setSelected] = useState(null);
    const [open, setOpen] = useState(false);

    const navigate = useNavigate();
    const role = localStorage.getItem("role");
    const { showSuccess, showError } = useNotification();

    const loadContacts = async () => {
        try {
            const res = await getContacts({
                PageNumber: pageNumber,
                PageSize: pageSize,
                Search: debouncedSearch || undefined
            });

            setContacts(res.data.items || []);
            setTotalPages(res.data.totalPages || 1);
        } catch (error) {
            showError(getErrorMessage(error));
            setContacts([]);
            setTotalPages(1);
        }
    };

    useEffect(() => {
        const timeout = setTimeout(() => {
            setDebouncedSearch(search);
            setPageNumber(1);
        }, 400);

        return () => clearTimeout(timeout);
    }, [search]);

    useEffect(() => {
        const load = async () => {
            await loadContacts();
        };

        load();
    }, [pageNumber, pageSize, debouncedSearch]);

    const handleDelete = async (id) => {
        const confirmed = window.confirm("Удалить этот контакт?");
        if (!confirmed) return;

        try {
            await deleteContact(id);
            showSuccess("Контакт удалён");
            await loadContacts();
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    return (
        <Layout>
            <Container className="page-container">
                <Typography className="title">Контакты</Typography>

                <div className="search-bar">
                    <TextField
                        fullWidth
                        placeholder="Поиск по ФИО, email или телефону"
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                    />

                    <Button variant="contained" onClick={() => navigate("/contact/new")}>
                        +
                    </Button>
                </div>

                <Paper className="contact-list">
                    <List>
                        {contacts.map((c) => (
                            <ListItem
                                key={c.id}
                                className="contact-item"
                                onClick={() => {
                                    setSelected(c);
                                    setOpen(true);
                                }}
                                secondaryAction={
                                    <Box className="contact-actions">
                                        <Button
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                navigate(`/contact/edit/${c.id}`);
                                            }}
                                        >
                                            Изм
                                        </Button>

                                        <Button
                                            color="error"
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                handleDelete(c.id);
                                            }}
                                        >
                                            Удалить
                                        </Button>
                                    </Box>
                                }
                            >
                                <ListItemText
                                    primary={`${c.lastName || ""} ${c.firstName || ""} ${c.middleName || ""}`}
                                    secondary={
                                        <>
                                            {c.email && <div>{c.email}</div>}

                                            {role === "ADMIN" && c.ownerUsername && (
                                                <div>Владелец: {c.ownerUsername}</div>
                                            )}

                                            {c.phones && c.phones.length > 0 && (
                                                <div>
                                                    Телефоны: {c.phones.map((p) => p.number).join(", ")}
                                                </div>
                                            )}
                                        </>
                                    }
                                />
                            </ListItem>
                        ))}
                    </List>
                </Paper>

                <Box sx={{ display: "flex", justifyContent: "center", mt: 2 }}>
                    <Pagination
                        count={totalPages}
                        page={pageNumber}
                        onChange={(event, value) => setPageNumber(value)}
                        color="primary"
                    />
                </Box>
            </Container>

            <ContactDrawer
                open={open}
                onClose={() => setOpen(false)}
                contact={selected}
            />
        </Layout>
    );
}

export default ContactsPage;