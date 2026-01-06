import { toast } from "react-hot-toast";

function DeleteDepartmentModal({ isOpen, onClose, onConfirm, department }) {

    if (!isOpen || !department) return null;

    const handleDelete = async () => {
        try {
            await onConfirm(department.departmentId);
            onClose();
        } catch (err) {
            const message = err.response?.data?.message || "Failed to delete department.";
            toast.error(message, { duration: 3000 });
        }
    };


    return (
        <div
            className={`fixed inset-0 flex items-center justify-center bg-black bg-opacity-30 
        transition-opacity duration-300 ${isOpen ? "opacity-100" : "opacity-0 pointer-events-none"}`}
        >
            <div
                className={`bg-white p-6 rounded shadow-md w-96 transform transition-transform duration-300 
          ${isOpen ? "scale-100" : "scale-95"}`}
            >
                <h2 className="text-lg font-semibold mb-4">Confirm Delete</h2>
                <p className="mb-6">
                    Are you sure you want to delete{" "}
                    <span className="font-bold">{department.departmentName}</span>?
                </p>

                <div className="flex justify-end space-x-2">
                    <button onClick={onClose} className="px-4 py-2 bg-gray-200 rounded">
                        Cancel
                    </button>
                    <button
                        onClick={handleDelete}
                        className="px-4 py-2 bg-red-600 text-white rounded"
                    >
                        Delete
                    </button>
                </div>
            </div>
        </div>
    );
}

export default DeleteDepartmentModal;
