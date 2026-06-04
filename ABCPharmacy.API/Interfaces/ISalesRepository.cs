using ABCPharmacy.API.Models;

namespace ABCPharmacy.API.Interfaces
{
    public interface ISalesRepository
    {
        Task<SaleRecord> SellMedicineAsync(
            int medicineId,
            int quantity);

        Task<List<SaleRecord>>
            GetSalesAsync();
    }
}