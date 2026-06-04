using ABCPharmacy.API.Helpers;
using ABCPharmacy.API.Interfaces;
using ABCPharmacy.API.Models;

namespace ABCPharmacy.API.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly string _filePath;

        public MedicineRepository(IWebHostEnvironment environment)
        {
            _filePath = Path.Combine(
                environment.ContentRootPath,
                "Data",
                "medicines.json");
        }

        public async Task<List<Medicine>> GetAllMedicinesAsync()
        {
            return await JsonFileHelper.ReadAsync<Medicine>(_filePath);

        }

        public async Task<Medicine?> GetMedicineByIdAsync(int id)
        {
            var medicines = await GetAllMedicinesAsync();

            return medicines.FirstOrDefault(m => m.Id == id);

        }

        public async Task<Medicine?> GetMedicineByNameAsync(string fullName)

        {
            var medicines = await GetAllMedicinesAsync();

            return medicines.FirstOrDefault(m => m.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase));

        }

        public async Task<Medicine> AddMedicineAsync(
            Medicine medicine)
        {
            var medicines = await GetAllMedicinesAsync();

            medicine.Id = medicines.Any() ? medicines.Max(m => m.Id) + 1 : 1;

            medicine.CreatedOn = DateTime.UtcNow;

            medicines.Add(medicine);

            await JsonFileHelper.WriteAsync(_filePath, medicines);

            return medicine;
        }

        public async Task<bool> UpdateMedicineAsync(Medicine medicine)
        {
            var medicines = await GetAllMedicinesAsync();

            var existingMedicine = medicines.FirstOrDefault(m => m.Id == medicine.Id);

            if (existingMedicine == null)
            {
                return false;
            }

            existingMedicine.FullName = medicine.FullName;

            existingMedicine.Notes = medicine.Notes;

            existingMedicine.Expiry = medicine.Expiry;

            existingMedicine.Quantity = medicine.Quantity;

            existingMedicine.Price = medicine.Price;

            existingMedicine.Brand = medicine.Brand;

            await JsonFileHelper.WriteAsync(_filePath, medicines);

            return true;
        }
    }
}