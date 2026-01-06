import { useState } from "react";

export function useForm(initialValues) {
    const [form, setForm] = useState(initialValues);
    const [errors, setErrors] = useState({});

    const handleChange = (e) => {
        const { name, value } = e.target;
        setForm((prev) => ({ ...prev, [name]: value }));
        setErrors((prev) => ({ ...prev, [name]: "" }));
    };

    const resetForm = () => {
        setForm(initialValues);
        setErrors({});
    };

    return { form, errors, setErrors, handleChange, resetForm, setForm };
}
