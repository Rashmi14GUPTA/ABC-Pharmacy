import { useState } from "react";
import { sellMedicine } from "../services/medicineApi";

export default function SellMedicineForm({ medicine, onSold, onCancel }) {
    const [quantity, setQuantity] = useState(1);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError("");
        if (!medicine) return;
        if (quantity < 1) {
            setError("Quantity must be at least 1");
            return;
        }
        setLoading(true);
        try {
            await sellMedicine({ medicineId: medicine.id ?? medicine.Id, quantity });
            if (onSold) onSold();
        } catch (err) {
            setError(err.response?.data?.message || "Failed to record sale.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <form onSubmit={handleSubmit} style={{ maxWidth: 360 }}>
            <h3>Sell: {medicine?.fullName || medicine?.FullName}</h3>
            {error && <div style={{ color: "red" }}>{error}</div>}
            <div>
                <label>Available: </label>
                <strong>{medicine?.quantity ?? medicine?.Quantity}</strong>
            </div>
            <div style={{ marginTop: 8 }}>
                <label>Quantity to sell:</label><br />
                <input
                    type="number"
                    min={1}
                    max={medicine?.quantity ?? medicine?.Quantity}
                    value={quantity}
                    onChange={e => setQuantity(parseInt(e.target.value || "0", 10))}
                />
            </div>
            <div style={{ marginTop: 12 }}>
                <button type="submit" disabled={loading}>
                    {loading ? "Selling..." : "Confirm Sale"}
                </button>
                <button type="button" onClick={onCancel} style={{ marginLeft: 8 }}>
                    Cancel
                </button>
            </div>
        </form>
    );
}
