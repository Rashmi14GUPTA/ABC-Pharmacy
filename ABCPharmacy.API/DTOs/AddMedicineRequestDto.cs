namespace ABCPharmacy.API.DTOs
{
    public class MedicineResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public DateTime Expiry { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string Brand { get; set; } = string.Empty;

        public bool IsExpiringSoon { get; set; }

        public bool IsLowStock { get; set; }
    }
}