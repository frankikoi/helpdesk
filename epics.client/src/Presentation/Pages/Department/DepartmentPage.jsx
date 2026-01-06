import { useState, useEffect } from "react";
import { Building } from "lucide-react";
import { Trash2, Edit } from "lucide-react";
import ModuleCard from "@/Presentation/Component/ModuleCard";
import * as departmentApi from "@/Infastructure/Api/departmentApi";
import { toast, Toaster } from "react-hot-toast";
import { showToast } from "@/Presentation/Utils/toastHelper";
import Loader from "@/Presentation/Component/Loader.jsx";
import NoData from "@/Presentation/Component/NoData.jsx";
import AddDepartmentModal from "@/Presentation/Pages/Department/modals/AddDepartmentModal.jsx";
import UpdateDepartmentModal from "@/Presentation/Pages/Department/modals/UpdateDepartmentModal.jsx";
import DeleteDepartmentModal from "@/Presentation/Pages/Department/modals/DeleteDepartmentModal.jsx";
function DepartmentPage() {
    //For Modal
    const [isAddOpen, setIsAddOpen] = useState(false); // Add Department Modal
    const [isUpdateOpen, setIsUpdateOpen] = useState(false) // Update Department Modal
    const [isDeleteOpen, setIsDeleteOpen] = useState(false) // Delete Department Modal
    //END


    const [selectedDepartment, setSelectedDepartment] = useState(null);

    const [departments, setDepartments] = useState([]);

    const [loading, setLoading] = useState(false);
    //For Pagination
    const [currentPage, setCurrentPage] = useState(1);
    const itemsPerPage = 10; // adjust as needed

    const indexOfLastItem = currentPage * itemsPerPage;
    const indexOfFirstItem = indexOfLastItem - itemsPerPage;
    const currentDepartments = departments.slice(indexOfFirstItem, indexOfLastItem);
    const totalPages = Math.ceil(departments.length / itemsPerPage);
    //END
    const handleAddDepartment = async ({ departmentName, remarks }) => {
        const result = await departmentApi.createDepartment({ departmentName, remarks });

        if (result.success) {
            showToast(result.message, "success");
            setIsAddOpen(false);
            await fetchDepartments();
        } else {
            // throw so modal can catch and setErrors
            throw { response: { data: { message: result.message } } };
        }
    };

    const handleUpdateDepartment = async ({ departmentId, departmentName, remarks }) => {
        const result = await departmentApi.updateDepartment({ departmentId, departmentName, remarks });

        if (result.success) {
            showToast(result.message, "success");
            toast.success(result.message, { duration: 3000 });
            setIsUpdateOpen(false);
            await fetchDepartments();
        } else {
            throw { response: { data: { message: result.message } } };
        }
    };

    const handleDeleteDepartment = async (departmentId) => {
        const result = await departmentApi.deleteDepartmentById(departmentId);
        if (result.success) {
            showToast(result.message, "success");
            setSelectedDepartment(null); 
            setDepartments((prevDepartments) =>
                prevDepartments.filter((dep) => dep.departmentId !== departmentId)
            );
        } else {
            throw { response: { data: { message: result.message } } };
        }
    };



    const fetchDepartments = async () => {
        try {
            setLoading(true);
            const result = await departmentApi.getAllDepartment();
            if (result.success) {
                setDepartments(result.item);
            } else {
                showToast(result.message || "No departments found", "error");
            }
        } catch (err) {
            console.error("Error fetching departments", err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchDepartments();
    }, [])

    return (
        <div className="flex p-6 bg-gray-100">
            <ModuleCard
                icon={Building}
                title="Department"
                onAdd={() => setIsAddOpen(true)}
            >
                <div className="overflow-hidden rounded-2xl border border-gray-300 shadow">
                    {loading ? (
                        <Loader message="Fetching departments..." />
                    ) : departments.length === 0 ? (
                        <NoData message="No departments available" />
                    ) : (
                        <>
                            <table className="min-w-full bg-white border-collapse">
                                <thead className="bg-red-100">
                                    <tr>
                                        <th className="text-left p-3 font-semibold border-b border-gray-300">ID</th>
                                        <th className="text-left p-3 font-semibold border-b border-gray-300">Department</th>
                                        <th className="text-left p-3 font-semibold border-b border-gray-300">Remarks</th>
                                        <th className="text-left p-3 font-semibold border-b border-gray-300">Actions</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {currentDepartments.map((dep) => (
                                        <tr
                                            key={dep.departmentId}
                                            className="odd:bg-white even:bg-gray-50 hover:bg-gray-200 transition"
                                        >
                                            <td className="p-3 text-left border-b border-gray-200">{dep.departmentId}</td>
                                            <td className="p-3 text-left border-b border-gray-200">{dep.departmentName}</td>
                                            <td className="p-3 text-left border-b border-gray-200">{dep.remarks}</td>
                                            <td className="p-3 flex space-x-2 text-left border-b border-gray-200">
                                                <button
                                                    className="p-2 bg-yellow-100 rounded hover:bg-yellow-200 transition"
                                                    onClick={() => {
                                                        setSelectedDepartment(dep);
                                                        setIsUpdateOpen(true);
                                                    }}
                                                >
                                                    <Edit className="w-5 h-5 text-yellow-600" />
                                                </button>
                                                <button
                                                    className="p-2 bg-red-100 rounded hover:bg-red-200 transition"
                                                    onClick={() => {
                                                        setSelectedDepartment(dep);
                                                        setIsDeleteOpen(true);
                                                    }}
                                                >
                                                    <Trash2 className="w-5 h-5 text-red-600" />
                                                </button>
                                            </td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>

                            {/* Pagination controls */}
                            <div className="flex justify-between items-center p-3">
                                <button
                                    disabled={currentPage === 1}
                                    onClick={() => setCurrentPage((prev) => prev - 1)}
                                    className="px-3 py-1 bg-gray-200 rounded disabled:opacity-50"
                                >
                                    Previous
                                </button>
                                <span>
                                    Page {currentPage} of {totalPages}
                                </span>
                                <button
                                    disabled={currentPage === totalPages}
                                    onClick={() => setCurrentPage((prev) => prev + 1)}
                                    className="px-3 py-1 bg-gray-200 rounded disabled:opacity-50"
                                >
                                    Next
                                </button>
                            </div>
                        </>
                    )}
                </div>
            </ModuleCard>


            {/* Modal */}
            <AddDepartmentModal
                isOpen={isAddOpen}
                onClose={() => setIsAddOpen(false)}
                onSuccess={handleAddDepartment}
            />
            <UpdateDepartmentModal
                isOpen={isUpdateOpen}
                onClose={() => setIsUpdateOpen(false)}
                onSuccess={handleUpdateDepartment}
                department={selectedDepartment}
            />

            <DeleteDepartmentModal
                isOpen={isDeleteOpen}
                onClose={() => setIsDeleteOpen(false)}
                onConfirm={handleDeleteDepartment}
                department={selectedDepartment}
            />

            <Toaster position="bottom-right"
            />
        </div>
    );
}

export default DepartmentPage;
