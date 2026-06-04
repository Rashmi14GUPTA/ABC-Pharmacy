export default function SalesGrid({ sales }) {
    return (
        <div style={{ marginTop: 20 }}>
            <h2>Sales History</h2>
            <table border="1" cellPadding={8} style={{ width: "100%", borderCollapse: "collapse" }}>
                <thead>
                    <tr>
                        <th>Sale Id</th>
                        <th>Medicine</th>
                        <th>Quantity</th>
                        <th>Price</th>
                        <th>Total</th>
                        <th>Date</th>
                    </tr>
                </thead>
                <tbody>
                    {sales.length === 0 && (
                        <tr><td colSpan={6} style={{ textAlign: "center" }}>No sales yet</td></tr>
                    )}
                    {sales.map(s => (
                        <tr key={s.saleId ?? s.SaleId}>
                            <td>{s.saleId ?? s.SaleId}</td>
                            <td>{s.medicineName ?? s.MedicineName}</td>
                            <td>{s.quantitySold ?? s.QuantitySold}</td>
                            <td>₹{s.priceAtSale ?? s.PriceAtSale}</td>
                            <td>₹{s.totalAmount ?? s.TotalAmount}</td>
                            <td>{s.saleDate ?? s.SaleDate}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}
