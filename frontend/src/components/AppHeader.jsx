import { AppBar, Box, Button, Toolbar, Typography } from "@mui/material";
import { useNavigate } from "react-router-dom";
import "./AppHeader.css";

function AppHeader() {
    const navigate = useNavigate();
    const username = localStorage.getItem("username");
    const role = localStorage.getItem("role");

    const handleLogout = () => {
        localStorage.clear();
        navigate("/login");
    };

    return (
        <AppBar position="static" className="app-header">
            <Toolbar className="header-toolbar">

                <Typography
                    variant="h6"
                    className="header-logo"
                    onClick={() => navigate("/contacts")}
                >
                    📞 Телефонный справочник
                </Typography>

                <Box className="header-center">
                    <Button color="inherit" onClick={() => navigate("/contacts")}>
                        Контакты
                    </Button>

                    <Button color="inherit" onClick={() => navigate("/profile")}>
                        Профиль
                    </Button>

                    {role === "ADMIN" && (
                        <Button color="inherit" onClick={() => navigate("/admin")}>
                            Админ
                        </Button>
                    )}
                </Box>

                <Box className="header-right">
                    <Typography className="user-info">
                        {username} ({role})
                    </Typography>

                    <Button color="inherit" onClick={handleLogout}>
                        Выйти
                    </Button>
                </Box>

            </Toolbar>
        </AppBar>
    );
}

export default AppHeader;