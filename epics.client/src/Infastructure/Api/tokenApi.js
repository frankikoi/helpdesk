
import axios from "axios";


export const refreshToken = async (refreshToken) => {
    try {
        const response = await axios.post("api/JwtToken/RefreshToken", {
            refreshToken: refreshToken,
        });

        return response.data;
    } catch (error) {
        if (error.response?.status !== 401) {
            console.error(error);
        }
        throw error;
    }
}