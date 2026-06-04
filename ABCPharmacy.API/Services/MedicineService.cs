using ABCPharmacy.API.DTOs;
using ABCPharmacy.API.Interfaces;
using ABCPharmacy.API.Models;

namespace ABCPharmacy.API.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repository;

        public MedicineService(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MedicineResponseDto>> GetMedicinesAsync(string? search)
        {
            var medicines = await _repository.GetAllMedicinesAsync();

            // Search functionality
            if (!string.IsNullOrWhiteSpace(search))
            {
                medicines = medicines.Where(m => m.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Convert Model → DTO
            return medicines.Select(m => new MedicineResponseDto
            {
                    Id = m.Id,
                    FullName = m.FullName,
                    Expiry = m.Expiry,
                    Quantity = m.Quantity,
                    Price = m.Price,
                    Brand = m.Brand,

                    IsExpiringSoon = m.Expiry <= DateTime.Now.AddDays(30),
                    IsLowStock = m.Quantity < 10
            }).ToList();

        }

        public async Task<MedicineResponseDto> AddMedicineAsync(AddMedicineRequestDto request)
        {
            // Duplicate validation
            var existingMedicine = await _repository.GetMedicineByNameAsync(request.FullName);

            if (existingMedicine != null)
            {
                throw new Exception("Medicine already exists.");
            }

            // Convert DTO → Model
            var medicine = new Medicine
            {
                FullName = request.FullName,
                Notes = request.Notes,
                Expiry = request.Expiry,
                Quantity = request.Quantity,
                Price = request.Price,
                Brand = request.Brand
            };

            var addedMedicine =
                await _repository.AddMedicineAsync(medicine);


            // Model → Response DTO
            return new MedicineResponseDto
            {
                Id = addedMedicine.Id,
                FullName = addedMedicine.FullName,
                Expiry = addedMedicine.Expiry,
                Quantity = addedMedicine.Quantity,
                Price = addedMedicine.Price,
                Brand = addedMedicine.Brand,
                IsExpiringSoon = addedMedicine.Expiry <= DateTime.Now.AddDays(30),
                IsLowStock = addedMedicine.Quantity < 10
            };
        }
    }
}