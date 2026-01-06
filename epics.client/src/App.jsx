import { Routes, Route } from "react-router-dom";
import { Toaster } from "react-hot-toast";
import LoginPage from "./Presentation/Pages/LoginPage.jsx";
import ProtectedRoute from "./Presentation/Component/ProtectedRoute.jsx";
import LayoutPage from "./Presentation/Pages/Layout/LayoutPage.jsx";

import LandingPage from "./Presentation/Pages/LandingPage.jsx";
import UsersPage from "./Presentation/Pages/UsersPage.jsx";
import DepartmentPage from "./Presentation/Pages/Department/DepartmentPage.jsx";


function App() {
    return (
        <>
            <Toaster position="top-center" reverseOrder={false} />

            <Routes>
                {/* Login Route */}
                <Route index element={<LoginPage />} />

                {/* Dashboard routes wrapped with LayoutPage */}
                <Route
                    path="landing"
                    element={
                        <ProtectedRoute allowedRoles={["Administrator"]}>
                            <LayoutPage>
                                <LandingPage />
                            </LayoutPage>
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="users"
                    element={
                        <ProtectedRoute allowedRoles={["Administrator"]}>
                            <LayoutPage>
                                <UsersPage />
                            </LayoutPage>
                        </ProtectedRoute>
                    }
                />
                <Route
                    path="department"
                    element={
                        <ProtectedRoute allowedRoles={["Administrator"]}>
                            <LayoutPage>
                                <DepartmentPage />
                            </LayoutPage>
                        </ProtectedRoute>
                    }
                />

                {/* Catch-all route */}
                <Route path="*" element={<LoginPage />} />
            </Routes>
        </>
    );
}

export default App;
