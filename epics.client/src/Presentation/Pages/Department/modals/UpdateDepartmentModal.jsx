import { useEffect } from "react";
import { useForm } from "@/hooks/useForm";
import { toast } from "react-hot-toast";

function UpdateDepartmentModal({ isOpen, onClose, onSuccess, department }) {
    // initialize form with existing department values
    const { form, errors, setErrors, handleChange, resetForm, setForm } = useForm({
        departmentName: department?.departmentName || "",
        remarks: department?.remarks || "",
    });

    // update form when department prop changes
    useEffect(() => {
        if (isOpen && department) {
            setForm({
                departmentName: department.departmentName,
                remarks: department.remarks,
            });
            setErrors({}); // clear old errors
        }
    }, [isOpen, department]);


    const handleSubmit = async () => {
        let newErrors = {};
        if (!form.departmentName.trim()) {
            newErrors.departmentName = "Department name is required.";
        }
        if (!form.remarks.trim()) {
            newErrors.remarks = "Remarks are required.";
        }

        if (Object.keys(newErrors).length > 0) {
            setErrors(newErrors);
            return;
        }

        try {
            await onSuccess({ ...form, departmentId: department.departmentId });
            resetForm();
            onClose();
        } catch (err) {
            const backendMessage = err.response?.data?.message || "An error occurred.";
            setErrors({
                departmentName: backendMessage.includes("Department name") ? backendMessage : "",
                remarks: backendMessage.includes("Remarks") ? backendMessage : "",
            });
            toast.error(backendMessage, { duration: 3000 });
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
                <div className="flex justify-between items-center mb-4">
                    <h2 className="text-lg font-semibold">Update Department</h2>
                    <button onClick={onClose} className="text-gray-500 hover:text-gray-700 font-bold">
                        X
                    </button>
                </div>

                <hr className="mb-4" />

                <div>
                    <label className="block font-medium mb-1">Name</label>
                    <input
                        type="text"
                        name="departmentName"
                        value={form.departmentName}
                        onChange={handleChange}
                        className={`w-full border p-2 rounded transition-colors duration-200 
              ${errors.departmentName ? "border-red-500" : "border-gray-300"}`}
                    />
                    {errors.departmentName && (
                        <p className="text-red-600 text-sm mt-1">{errors.departmentName}</p>
                    )}

                    <label className="block font-medium mb-1 mt-4">Remarks</label>
                    <input
                        type="text"
                        name="remarks"
                        value={form.remarks}
                        onChange={handleChange}
                        className={`w-full border p-2 rounded transition-colors duration-200 
              ${errors.remarks ? "border-red-500" : "border-gray-300"}`}
                    />
                    {errors.remarks && (
                        <p className="text-red-600 text-sm mt-1">{errors.remarks}</p>
                    )}
                </div>

                <div className="flex justify-end space-x-2 mt-6">
                    <button onClick={onClose} className="px-4 py-2 bg-gray-200 rounded">
                        Cancel
                    </button>
                    <button
                        onClick={handleSubmit}
                        className="px-4 py-2 bg-blue-600 text-white rounded"
                    >
                        Update
                    </button>
                </div>
            </div>
        </div>
    );
}

export default UpdateDepartmentModal;
