using ABCPharmacy.API.DTOs;

namespace ABCPharmacy.API.Interfaces
{
    public interface ISalesService
    {
        Task<SaleResponseDto> SellMedicineAsync(SellMedicineRequestDto request);
        Task<List<SaleResponseDto>> GetSalesAsync();

    }
}