import { Box } from "@mui/material";
import AppHeader from "./AppHeader";
import AppFooter from "./AppFooter";

function Layout({ children }) {
    return (
        <Box className="layout">
            <AppHeader />
            <Box className="layout-content">{children}</Box>
            <AppFooter />
        </Box>
    );
}

export default Layout;