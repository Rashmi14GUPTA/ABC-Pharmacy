using ABCPharmacy.API.Helpers;
using ABCPharmacy.API.Interfaces;
using ABCPharmacy.API.Models;

namespace ABCPharmacy.API.Repositories
{
    public class SalesRepository : ISalesRepository
    {
        private readonly string _medicineFilePath;
        private readonly string _salesFilePath;

        public SalesRepository(IWebHostEnvironment environment)
        {
            _medicineFilePath = Path.Combine(environment.ContentRootPath, "Data", "medicines.json");

            _salesFilePath = Path.Combine(environment.ContentRootPath, "Data", "sales.json");

        }

        public async Task<SaleRecord> SellMedicineAsync(int medicineId, int quantity)
        {
            var medicines = await JsonFileHelper.ReadAsync<Medicine>(_medicineFilePath);

            var medicine = medicines.FirstOrDefault(m => m.Id == medicineId);

            if (medicine == null)
            {
                throw new Exception("Medicine not found.");
            }

            if (medicine.Quantity < quantity)
            {
                throw new Exception("Insufficient stock.");

            }

            // Reduce stock
            medicine.Quantity -= quantity;

            // Save updated medicines
            await JsonFileHelper.WriteAsync(_medicineFilePath, medicines);

            // Read existing sales
            var sales = await JsonFileHelper.ReadAsync<SaleRecord>(_salesFilePath);

            // Create sale record
            var sale = new SaleRecord
            {
                SaleId = sales.Any() ? sales.Max(s => s.SaleId) + 1 : 1,

                MedicineId = medicine.Id,

                MedicineName = medicine.FullName,


                QuantitySold = quantity,

                PriceAtSale = medicine.Price,


                TotalAmount =  medicine.Price * quantity,

                SaleDate = DateTime.Now

            };

            sales.Add(sale);

            // Save sales
            await JsonFileHelper.WriteAsync(_salesFilePath, sales);
            return sale;
        }

        public async Task<List<SaleRecord>> GetSalesAsync()
        {
            return await JsonFileHelper.ReadAsync<SaleRecord>(_salesFilePath);
        }
    }
}