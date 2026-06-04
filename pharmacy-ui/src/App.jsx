import { useEffect, useState } from "react";
import MedicineGrid from "./components/medicineGrid";
import AddMedicineForm from "./components/AddMedicineForm";
import SellMedicineForm from "./components/SellMedicineForm";
import SalesGrid from "./components/SalesGrid";
import { getMedicines, getSales } from "./services/medicineApi";

function App() {
    const [medicines, setMedicines] = useState([]);
    const [loading, setLoading] = useState(true);
    const [search, setSearch] = useState("");
    const [searchInput, setSearchInput] = useState("");
    const [showAddForm, setShowAddForm] = useState(false);
    const [showSellForm, setShowSellForm] = useState(false);
    const [selectedMedicine, setSelectedMedicine] = useState(null);
    const [sales, setSales] = useState([]);
    const [showSales, setShowSales] = useState(false);

    const fetchMedicines = async (searchTerm = "") => {
        setLoading(true);
        try {
            const data = await getMedicines(searchTerm);
            setMedicines(data);
        } catch (error) {
            console.error("Error fetching medicines:", error);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        const fetch = async () => {
            await fetchMedicines(search);
        };
        fetch();
    }, [search]);

    const handleSearch = (e) => {
        e.preventDefault();
        setSearch(searchInput.trim());
    };


    const handleRefresh = () => {
        fetchMedicines(search);
        setShowAddForm(false);
    };

    const fetchSales = async () => {
        try {
            const data = await getSales();
            setSales(data);
        } catch (err) {
            console.error("Error fetching sales:", err);
        }
    };

    const handleSell = (medicine) => {
        setSelectedMedicine(medicine);
        setShowSellForm(true);
    };

    const handleSold = async () => {
        // After sale: refresh medicines and sales, close modal
        await fetchMedicines(search);
        await fetchSales();
        setShowSellForm(false);
    };

    return (
        <div style={{ padding: "20px", fontFamily: "Arial" }}>
            <h1>ABC Pharmacy</h1>

            <button
                onClick={() => setShowAddForm(true)}
                style={{ marginBottom: 20, padding: "8px 16px", fontSize: 16 }}
            >
                Add New Medicine
            </button>

            

            {showAddForm && (
                <div style={{
                    position: "fixed",
                    top: 0,
                    left: 0,
                    width: "100vw",
                    height: "100vh",
                    background: "rgba(0,0,0,0.3)",
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    zIndex: 1000
                }}>
                    <div style={{ background: "#fff", padding: 30, borderRadius: 8, minWidth: 350, position: "relative" }}>
                        <button
                            onClick={() => setShowAddForm(false)}
                            style={{ position: "absolute", top: 10, right: 10, fontSize: 18, background: "none", border: "none", cursor: "pointer" }}
                            aria-label="Close"
                        >
                            ×
                        </button>
                        <AddMedicineForm onAdd={handleRefresh} />
                    </div>
                </div>
            )}

            {showSellForm && selectedMedicine && (
                <div style={{
                    position: "fixed",
                    top: 0,
                    left: 0,
                    width: "100vw",
                    height: "100vh",
                    background: "rgba(0,0,0,0.3)",
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "center",
                    zIndex: 1000
                }}>
                    <div style={{ background: "#fff", padding: 20, borderRadius: 8, minWidth: 320, position: "relative" }}>
                        <button
                            onClick={() => setShowSellForm(false)}
                            style={{ position: "absolute", top: 8, right: 8, fontSize: 18, background: "none", border: "none", cursor: "pointer" }}
                            aria-label="Close"
                        >
                            ×
                        </button>
                        <SellMedicineForm medicine={selectedMedicine} onSold={handleSold} onCancel={() => setShowSellForm(false)} />
                    </div>
                </div>
            )}

            <div style={{ display: "flex", alignItems: "center", gap: 12, marginBottom: 20 }}>
                <form onSubmit={handleSearch} style={{ margin: 0 }}>
                <input
                    type="text"
                    placeholder="Search by medicine name..."
                    value={searchInput}
                    onChange={e => setSearchInput(e.target.value)}
                    style={{ padding: 6, width: 250 }}
                />
                <button type="submit" style={{ marginLeft: 8 }}>
                    Search
                </button>
                <button type="button" style={{ marginLeft: 8 }} onClick={() => { setSearchInput(""); setSearch(""); }}>
                    Clear
                </button>
                </form>

                <div>
                    <button onClick={() => { setShowSales(s => !s); if (!showSales) fetchSales(); }}>
                        {showSales ? "Hide Sales" : "Show Sales"}
                    </button>
                </div>
            </div>

            {loading ? (
                <p>Loading medicines...</p>
            ) : (
                <MedicineGrid medicines={medicines} onSell={handleSell} />
            )}

            {showSales && <SalesGrid sales={sales} />}
        </div>
    );
}

export default App;