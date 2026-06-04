import { useState } from "react";
import { addMedicine } from "../services/medicineApi";

export default function AddMedicineForm({ onAdd, onCancel }) {
    const [form, setForm] = useState({
        fullName: "",
        notes: "",
        expiry: "",
        quantity: 1,
        price: "",
        brand: ""
    });

    const [errors, setErrors] = useState({});
    const [formError, setFormError] = useState("");
    const [loading, setLoading] = useState(false);

    const styles = {
        row: { marginBottom: 12, display: "flex", flexDirection: "column" },
        label: { fontWeight: 600, marginBottom: 6 },
        input: { padding: 8, fontSize: 14, borderRadius: 4, border: "1px solid #ccc" },
        textarea: { padding: 8, fontSize: 14, borderRadius: 4, border: "1px solid #ccc", minHeight: 80 }
    };

    const validate = () => {
        const e = {};
        if (!form.fullName || form.fullName.trim().length === 0) e.fullName = "Name is required";
        if (!form.notes || form.notes.trim().length === 0) e.notes = "Notes are required";
        if (!form.expiry) e.expiry = "Expiry date is required";
        if (!form.quantity || Number(form.quantity) < 1) e.quantity = "Quantity must be at least 1";
        if (!form.price || Number(form.price) <= 0) e.price = "Price must be greater than 0";
        if (!form.brand || form.brand.trim().length === 0) e.brand = "Brand is required";
        setErrors(e);
        return Object.keys(e).length === 0;
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setForm(prev => ({ ...prev, [name]: value }));
    };

    const handlePriceBlur = () => {
        const v = parseFloat(form.price || 0);
        if (!isNaN(v)) {
            // keep two decimal places
            setForm(prev => ({ ...prev, price: Number(v.toFixed(2)) }));
        }
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setFormError("");
        if (!validate()) return;
        setLoading(true);

        const payload = {
            FullName: form.fullName,
            Notes: form.notes,
            Expiry: form.expiry,
            Quantity: Number(form.quantity),
            Price: Number(Number(form.price).toFixed(2)),
            Brand: form.brand
        };

        try {
            await addMedicine(payload);
            setForm({ fullName: "", notes: "", expiry: "", quantity: 1, price: "", brand: "" });
            setErrors({});
            if (onAdd) onAdd();
        } catch (err) {
            setFormError(err.response?.data?.message || "Failed to add medicine.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <form onSubmit={handleSubmit} style={{ marginBottom: 30, maxWidth: 640 }}>
            <h2 style={{ marginTop: 0 }}>Add New Medicine</h2>
            {formError && <div style={{ color: "red", marginBottom: 8 }}>{formError}</div>}

            <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 12 }}>
                <div style={styles.row}>
                    <label style={styles.label}>Medicine Name</label>
                    <input name="fullName" value={form.fullName} onChange={handleChange} maxLength={100} style={styles.input} />
                    {errors.fullName && <small style={{ color: "#c00" }}>{errors.fullName}</small>}
                </div>

                <div style={styles.row}>
                    <label style={styles.label}>Brand</label>
                    <input name="brand" value={form.brand} onChange={handleChange} maxLength={100} style={styles.input} />
                    {errors.brand && <small style={{ color: "#c00" }}>{errors.brand}</small>}
                </div>

                <div style={styles.row}>
                    <label style={styles.label}>Expiry Date</label>
                    <input type="date" name="expiry" value={form.expiry} onChange={handleChange} style={styles.input} />
                    {errors.expiry && <small style={{ color: "#c00" }}>{errors.expiry}</small>}
                </div>

                <div style={styles.row}>
                    <label style={styles.label}>Quantity</label>
                    <input type="number" name="quantity" value={form.quantity} onChange={handleChange} min={1} style={styles.input} />
                    {errors.quantity && <small style={{ color: "#c00" }}>{errors.quantity}</small>}
                </div>

                <div style={styles.row}>
                    <label style={styles.label}>Price</label>
                    <input type="number" name="price" value={form.price} onChange={handleChange} min={0.01} step={0.01} onBlur={handlePriceBlur} style={styles.input} />
                    {errors.price && <small style={{ color: "#c00" }}>{errors.price}</small>}
                </div>

                <div style={{ gridColumn: "1 / -1", ...styles.row }}>
                    <label style={styles.label}>Notes</label>
                    <textarea name="notes" value={form.notes} onChange={handleChange} maxLength={500} style={styles.textarea} />
                    {errors.notes && <small style={{ color: "#c00" }}>{errors.notes}</small>}
                </div>
            </div>

            <div style={{ marginTop: 16, display: "flex", gap: 8 }}>
                <button type="submit" disabled={loading} style={{ padding: "10px 16px", fontSize: 15, borderRadius: 6 }}>
                    {loading ? "Adding..." : "Add Medicine"}
                </button>
                {onCancel && (
                    <button type="button" onClick={onCancel} style={{ padding: "10px 12px", borderRadius: 6 }}>
                        Cancel
                    </button>
                )}
            </div>
        </form>
    );
}
