import { Navigate, Route, Routes } from "react-router-dom";
import ProtectedRoute from "./components/ProtectedRoute";
import AdminRoute from "./components/AdminRoute";

import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import ContactsPage from "./pages/ContactsPage";
import ProfilePage from "./pages/ProfilePage";
import AdminPage from "./pages/AdminPage";
import ContactDetailsPage from "./pages/ContactDetailsPage.jsx";
import ContactFormPage from "./pages/ContactFormPage";

function App() {
    return (
        <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />

            <Route
                path="/contacts"
                element={
                    <ProtectedRoute>
                        <ContactsPage />
                    </ProtectedRoute>
                }
            />

            <Route
                path="/contact/:id"
                element={
                    <ProtectedRoute>
                        <ContactDetailsPage />
                    </ProtectedRoute>
                }
            />

            <Route
                path="/contact/new"
                element={
                    <ProtectedRoute>
                        <ContactFormPage />
                    </ProtectedRoute>
                }
            />

            <Route
                path="/contact/edit/:id"
                element={
                    <ProtectedRoute>
                        <ContactFormPage />
                    </ProtectedRoute>
                }
            />

            <Route
                path="/profile"
                element={
                    <ProtectedRoute>
                        <ProfilePage />
                    </ProtectedRoute>
                }
            />

            <Route
                path="/admin"
                element={
                    <AdminRoute>
                        <AdminPage />
                    </AdminRoute>
                }
            />

            <Route path="*" element={<Navigate to="/contacts" />} />
        </Routes>
    );
}

export default App;