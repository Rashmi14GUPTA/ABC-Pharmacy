using ABCPharmacy.API.DTOs;
using ABCPharmacy.API.Interfaces;

namespace ABCPharmacy.API.Services
{
    public class SalesService : ISalesService

    {
        private readonly ISalesRepository _repository;


        public SalesService(ISalesRepository repository)

        {
            _repository = repository;
        }

        public async Task<SaleResponseDto> SellMedicineAsync(SellMedicineRequestDto request)
        {
            var sale = await _repository.SellMedicineAsync(request.MedicineId, request.Quantity);

            return new SaleResponseDto
            {
                SaleId = sale.SaleId,

                MedicineId = sale.MedicineId,

                MedicineName = sale.MedicineName,

                QuantitySold = sale.QuantitySold,

                PriceAtSale = sale.PriceAtSale,

                TotalAmount = sale.TotalAmount,

                SaleDate = sale.SaleDate.ToString("yyyy-MM-dd")
            };
        }

        public async Task<List<SaleResponseDto>> GetSalesAsync()
        {
            var sales = await _repository.GetSalesAsync();

            return sales.Select(s => new SaleResponseDto
            {
                    SaleId = s.SaleId,

                    MedicineId = s.MedicineId,

                    MedicineName = s.MedicineName,

                    QuantitySold = s.QuantitySold,

                    PriceAtSale = s.PriceAtSale,

                    TotalAmount = s.TotalAmount,

                    SaleDate = s.SaleDate.ToString("yyyy-MM-dd")
            }).ToList();

        }
    }
}