using ABCPharmacy.API.DTOs;

namespace ABCPharmacy.API.Interfaces
{
    public interface IMedicineService
    {
        Task<List<MedicineResponseDto>> GetMedicinesAsync(string? search);

        Task<MedicineResponseDto> AddMedicineAsync(
            AddMedicineRequestDto request);
    }
}