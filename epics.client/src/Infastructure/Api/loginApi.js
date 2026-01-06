import axios from "axios";

export const login = async (loginData) => {
    try {
        const response = await axios.post("/api/login", loginData);

        return response.data;
    } catch (error) {
        console.error("Error generating token:", error);
        throw error;
    }
};


