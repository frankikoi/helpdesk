import axios from "axios";

function isTokenExpired(token) {
    try {
        const payload = JSON.parse(atob(token.split(".")[1]));
        const expiry = payload.exp * 1000;
        return Date.now() > expiry;
    } catch {
        return true;
    }
}

const api = axios.create({
    baseURL: "/api",
});

api.interceptors.request.use(async (config) => {
    let token = localStorage.getItem("jwt");
    const refreshToken = localStorage.getItem("refreshToken");

    if (token && isTokenExpired(token)) {
        try {
            const res = await axios.post("/api/JwtToken/RefreshToken", { refreshToken });

            //match backend response shape
            const newToken = res.data.item.token;
            const newRefreshToken = res.data.item.refreshToken;

            localStorage.setItem("jwt", newToken);
            localStorage.setItem("refreshToken", newRefreshToken);

            token = newToken;
        } catch (err) {
            localStorage.removeItem("jwt");
            localStorage.removeItem("refreshToken");
            window.location.href = "/";
            throw err;
        }
    }

    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});


api.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response?.status === 401) {
            localStorage.removeItem("jwt");
            localStorage.removeItem("refreshToken");
            window.location.href = "/";
        }
        return Promise.reject(error);
    }
);

export default api;
