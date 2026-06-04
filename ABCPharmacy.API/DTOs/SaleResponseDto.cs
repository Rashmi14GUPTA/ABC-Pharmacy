namespace ABCPharmacy.API.DTOs
{
    public class SaleResponseDto
    {
        public int SaleId { get; set; }

        public int MedicineId { get; set; }

        public string MedicineName { get; set; }
            = string.Empty;

        public int QuantitySold { get; set; }

        public decimal PriceAtSale { get; set; }

        public decimal TotalAmount { get; set; }

        public string SaleDate { get; set; }
            = string.Empty;
    }
}