using ABCPharmacy.API.Models;

namespace ABCPharmacy.API.Interfaces
{
    public interface IMedicineRepository
    {
        Task<List<Medicine>> GetAllMedicinesAsync();

        Task<Medicine?> GetMedicineByIdAsync(int id);

        Task<Medicine?> GetMedicineByNameAsync(string fullName);

        Task<Medicine> AddMedicineAsync(Medicine medicine);

        Task<bool> UpdateMedicineAsync(Medicine medicine);
    }
}