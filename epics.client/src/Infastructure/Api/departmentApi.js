import api from "./apiConfig";


export const createDepartment = async (department) => {
    try {
        const response = await api.post("/Department/CreateDepartment", department);

        return response.data;
    } catch (error) {
        console.error("Error creating department:", error);
        throw error;
    }
};

export const updateDepartment = async (department) => {
    try {
        const response = await api.put("/Department/UpdateDepartment", department);
        return response.data;
    } catch (error) {
        console.error("Error updating department: ", error);
        throw error;
    }
}

export const deleteDepartmentById = async (departmentId) => {
    try {
        const response = await api.delete(`/Department/DeleteDepartmentById/${departmentId}`);
        return response.data;
    } catch (error) {
        console.error("Error deleting department: ", error);
        throw error;
    }
};


export const getAllDepartment = async () => {
    try {
        const response = await api.get("/Department/GetAllDepartment");

        return response.data;
    } catch (error) {
        console.error("Error retrieving department:", error);
        throw error;
    }
};

