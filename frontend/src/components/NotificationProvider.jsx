import { useState } from "react";
import { Alert, Snackbar } from "@mui/material";
import { NotificationContext } from "./notificationContext";

export function NotificationProvider({ children }) {
    const [notification, setNotification] = useState({
        open: false,
        message: "",
        severity: "info"
    });

    const showNotification = (message, severity = "info") => {
        setNotification({
            open: true,
            message,
            severity
        });
    };

    const showSuccess = (message) => {
        showNotification(message, "success");
    };

    const showError = (message) => {
        showNotification(message, "error");
    };

    const showInfo = (message) => {
        showNotification(message, "info");
    };

    const showWarning = (message) => {
        showNotification(message, "warning");
    };

    const handleClose = () => {
        setNotification((prev) => ({
            ...prev,
            open: false
        }));
    };

    return (
        <NotificationContext.Provider
            value={{
                showNotification,
                showSuccess,
                showError,
                showInfo,
                showWarning
            }}
        >
            {children}

            <Snackbar
                open={notification.open}
                autoHideDuration={4000}
                onClose={handleClose}
                anchorOrigin={{
                    vertical: "bottom",
                    horizontal: "right"
                }}
            >
                <Alert
                    onClose={handleClose}
                    severity={notification.severity}
                    variant="filled"
                    sx={{ width: "100%" }}
                >
                    {notification.message}
                </Alert>
            </Snackbar>
        </NotificationContext.Provider>
    );
}