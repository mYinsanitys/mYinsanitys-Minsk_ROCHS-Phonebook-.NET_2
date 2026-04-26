import { Container, Paper, Typography } from "@mui/material";
import AppHeader from "../components/AppHeader";

function ProfilePage() {
    const username = localStorage.getItem("username");
    const email = localStorage.getItem("email");
    const role = localStorage.getItem("role");

    return (
        <>
            <AppHeader />

            <Container maxWidth="sm" sx={{ mt: 4 }}>
                <Paper elevation={3} sx={{ p: 4 }}>
                    <Typography variant="h4" mb={3}>
                        Профиль
                    </Typography>

                    <Typography variant="body1" mb={2}>
                        <strong>Имя пользователя:</strong> {username}
                    </Typography>

                    <Typography variant="body1" mb={2}>
                        <strong>Электронная почта:</strong> {email}
                    </Typography>

                    <Typography variant="body1">
                        <strong>Роль:</strong> {role}
                    </Typography>
                </Paper>
            </Container>
        </>
    );
}

export default ProfilePage;