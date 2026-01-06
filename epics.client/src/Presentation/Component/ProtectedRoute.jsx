import { Navigate } from "react-router-dom";
import { jwtDecode } from "jwt-decode";
import * as tokenApi from "@/Infastructure/Api/tokenApi";
import { useState, useEffect } from "react";

const ProtectedRoute = ({ children, allowedRoles }) => {
    const [isAuthorized, setIsAuthorized] = useState(null);
    const [token, setToken] = useState(() => localStorage.getItem("jwt"));
    const refreshToken = localStorage.getItem("refreshToken");

    useEffect(() => {
        const checkAuth = async () => {
            if (!token) {
                setIsAuthorized(false);
                return;
            }

            try {
                const decoded = jwtDecode(token);
                const now = Date.now() / 1000;

                if (decoded.exp && decoded.exp < now) {
                    try {
                        const response = await tokenApi.refreshToken(refreshToken);

                        localStorage.setItem("jwt", response.item.token);
                        localStorage.setItem("refreshToken", response.item.refreshToken);
                        setToken(response.item.token);

                        setIsAuthorized(true);
                        return;
                    } catch {
                        localStorage.clear();
                        setIsAuthorized(false);
                        return;
                    }
                }

                const role =
                    decoded?.role ||
                    decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];

                if (allowedRoles && !allowedRoles.includes(role)) {
                    setIsAuthorized(false);
                    return;
                }

                setIsAuthorized(true);
            } catch {
                localStorage.clear();
                setIsAuthorized(false);
            }
        };

        checkAuth();
    }, [token, allowedRoles]);

    if (isAuthorized === null) return <div>Loading...</div>;

    return isAuthorized ? children : <Navigate to="/" />;
};


export default ProtectedRoute;
