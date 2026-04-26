import { useEffect, useState } from "react";
import {
    Alert,
    Box,
    Button,
    Chip,
    Container,
    Paper,
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableRow,
    Typography
} from "@mui/material";
import Layout from "../components/Layout";
import {
    getUsers,
    blockUser,
    unblockUser,
    deleteUser,
    exportContactsExcel
} from "../api/axios";
import { useNotification } from "../components/notificationContext";
import { getErrorMessage } from "../utils/errorUtils";

function AdminPage() {
    const [users, setUsers] = useState([]);
    const currentUsername = localStorage.getItem("username");
    const { showSuccess, showError } = useNotification();

    const loadUsers = async () => {
        try {
            const res = await getUsers();
            setUsers(res.data);
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    useEffect(() => {
        const load = async () => {
            await loadUsers();
        };

        load();
    }, []);

    const handleBlock = async (id) => {
        try {
            await blockUser(id);
            showSuccess("Пользователь заблокирован");
            await loadUsers();
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    const handleUnblock = async (id) => {
        try {
            await unblockUser(id);
            showSuccess("Пользователь разблокирован");
            await loadUsers();
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    const handleDelete = async (id, username) => {
        const confirmed = window.confirm(`Удалить пользователя ${username}?`);
        if (!confirmed) return;

        try {
            await deleteUser(id);
            showSuccess("Пользователь удалён");
            await loadUsers();
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    const handleExportExcel = async () => {
        try {
            const res = await exportContactsExcel();

            const url = window.URL.createObjectURL(new Blob([res.data]));
            const link = document.createElement("a");

            link.href = url;
            link.setAttribute("download", "contacts.xlsx");
            document.body.appendChild(link);
            link.click();

            link.remove();
            window.URL.revokeObjectURL(url);

            showSuccess("Excel-файл скачан");
        } catch (error) {
            showError(getErrorMessage(error));
        }
    };

    return (
        <Layout>
            <Container maxWidth="lg" sx={{ mt: 4 }}>
                <Box sx={{ display: "flex", justifyContent: "space-between", mb: 3 }}>
                    <Typography variant="h4">
                        Панель администратора
                    </Typography>

                    <Button variant="contained" onClick={handleExportExcel}>
                        Экспорт Excel
                    </Button>
                </Box>

                        <Paper elevation={2}>
                    <Table>
                        <TableHead>
                            <TableRow>
                                <TableCell>ID</TableCell>
                                <TableCell>Username</TableCell>
                                <TableCell>Email</TableCell>
                                <TableCell>Роль</TableCell>
                                <TableCell>Статус</TableCell>
                                <TableCell align="right">Действия</TableCell>
                            </TableRow>
                        </TableHead>

                        <TableBody>
                            {users.map((user) => {
                                const isCurrentUser = user.username === currentUsername;

                                return (
                                    <TableRow key={user.id}>
                                        <TableCell>{user.id}</TableCell>
                                        <TableCell>{user.username}</TableCell>
                                        <TableCell>{user.email}</TableCell>
                                        <TableCell>{user.role}</TableCell>
                                        <TableCell>
                                            {user.enabled ? (
                                                <Chip label="Активен" color="success" size="small" />
                                            ) : (
                                                <Chip label="Заблокирован" color="error" size="small" />
                                            )}
                                        </TableCell>

                                        <TableCell align="right">
                                            <Box sx={{ display: "flex", gap: 1, justifyContent: "flex-end" }}>
                                                {user.enabled ? (
                                                    <Button
                                                        variant="outlined"
                                                        color="warning"
                                                        disabled={isCurrentUser}
                                                        onClick={() => handleBlock(user.id)}
                                                    >
                                                        Заблокировать
                                                    </Button>
                                                ) : (
                                                    <Button
                                                        variant="outlined"
                                                        color="success"
                                                        onClick={() => handleUnblock(user.id)}
                                                    >
                                                        Разблокировать
                                                    </Button>
                                                )}

                                                <Button
                                                    variant="outlined"
                                                    color="error"
                                                    disabled={isCurrentUser}
                                                    onClick={() => handleDelete(user.id, user.username)}
                                                >
                                                    Удалить
                                                </Button>
                                            </Box>
                                        </TableCell>
                                    </TableRow>
                                );
                            })}
                        </TableBody>
                    </Table>
                </Paper>
            </Container>
        </Layout>
    );
}

export default AdminPage;