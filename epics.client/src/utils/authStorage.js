import { jwtDecode } from "jwt-decode";

export const hasValidSession = () => {
    const token = localStorage.getItem("jwt");
    const refreshToken = localStorage.getItem("refreshToken");

    if (!token || !refreshToken) return false;

    try {
        jwtDecode(token);
        return true;
    } catch {
        return false;
    }
};

export const clearSession = () => {
    localStorage.removeItem("jwt");
    localStorage.removeItem("refreshToken");
};
