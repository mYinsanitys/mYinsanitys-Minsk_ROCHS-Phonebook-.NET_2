import { useState } from "react";
import { useForm } from "react-hook-form";
import {
    Alert,
    Box,
    Button,
    Container,
    Link,
    Paper,
    TextField,
    Typography,
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import api from "../api/axios";
import { useNotification } from "../components/notificationContext";
import { getErrorMessage } from "../utils/errorUtils";

function LoginPage() {
    const navigate = useNavigate();
    const [serverError, setServerError] = useState("");
    const { showSuccess, showError } = useNotification();

    const {
        register,
        handleSubmit,
        formState: { errors, isSubmitting },
    } = useForm();

    const onSubmit = async (data) => {
        try {
            setServerError("");

            const response = await api.post("/auth/login", {
                username: data.username,
                password: data.password,
            });

            localStorage.setItem("token", response.data.token);
            localStorage.setItem("username", response.data.username);
            localStorage.setItem("email", response.data.email);
            localStorage.setItem("role", response.data.role);

            showSuccess("Вход выполнен успешно");
            navigate("/contacts");
        } catch (error) {
            const message = getErrorMessage(error);
            setServerError(message);
            showError(message);
        }
    };

    return (
        <Container maxWidth="sm" sx={{ mt: 10 }}>
            <Paper elevation={3} sx={{ p: 4 }}>
                <Typography variant="h4" mb={3} textAlign="center">
                    Авторизация
                </Typography>

                {serverError && (
                    <Alert severity="error" sx={{ mb: 2 }}>
                        {serverError}
                    </Alert>
                )}

                <Box component="form" onSubmit={handleSubmit(onSubmit)}>
                    <TextField
                        label="Username"
                        fullWidth
                        margin="normal"
                        {...register("username", { required: "Введите username" })}
                        error={!!errors.username}
                        helperText={errors.username?.message}
                    />

                    <TextField
                        label="Пароль"
                        type="password"
                        fullWidth
                        margin="normal"
                        {...register("password", { required: "Введите пароль" })}
                        error={!!errors.password}
                        helperText={errors.password?.message}
                    />

                    <Button
                        type="submit"
                        variant="contained"
                        fullWidth
                        sx={{ mt: 3 }}
                        disabled={isSubmitting}
                    >
                        Войти
                    </Button>

                    <Typography sx={{ mt: 2, textAlign: "center" }}>
                        Нет аккаунта?{" "}
                        <Link component="button" onClick={() => navigate("/register")}>
                            Зарегистрироваться
                        </Link>
                    </Typography>
                </Box>
            </Paper>
        </Container>
    );
}

export default LoginPage;