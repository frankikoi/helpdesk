import { toast } from "react-hot-toast";

export const showToast = (message, type = "success") => {
    toast.dismiss(); // clears existing toasts
    if (type === "success") {
        toast.success(message, { id: "single-toast", duration: 3000 });
    } else {
        toast.error(message, { id: "single-toast", duration: 3000 });
    }
};
