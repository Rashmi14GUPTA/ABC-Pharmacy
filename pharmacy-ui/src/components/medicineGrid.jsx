export default function MedicineGrid({
    medicines,
    onSell
}) {

    const getRowColor = (medicine) => {
        if (medicine.isExpiringSoon) {
            return "#ffcccc";
        }
        if (medicine.isLowStock) {
            return "#fff3b0";
        }
        return "white";
    };

    return (
        <table
            border="1"
            cellPadding="10"
            style={{
                width: "100%",
                borderCollapse: "collapse"
            }}
        >
            <thead>
                <tr>
                    <th>Name</th>
                    <th>Expiry Date</th>
                    <th>Quantity</th>
                    <th>Price</th>
                    <th>Brand</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                {medicines.map((medicine) => (
                    <tr
                        key={medicine.id}
                        style={{ backgroundColor: getRowColor(medicine) }}
                    >
                        <td>{medicine.fullName || medicine.FullName}</td>
                        <td>
                            {medicine.expiry || medicine.Expiry
                                ? new Date(medicine.expiry || medicine.Expiry).toLocaleDateString()
                                : "-"}
                        </td>
                        <td>{medicine.quantity ?? medicine.Quantity}</td>
                        <td>₹{medicine.price ?? medicine.Price}</td>
                        <td>{medicine.brand || medicine.Brand}</td>
                        <td>
                            <button
                                onClick={() => (typeof onSell === 'function' ? onSell(medicine) : null)}
                                style={{ padding: '8px 14px', fontSize: 14, borderRadius: 6, cursor: 'pointer' }}
                            >
                                Sell
                            </button>
                        </td>
                    </tr>
                ))}
            </tbody>
        </table>
    );
}