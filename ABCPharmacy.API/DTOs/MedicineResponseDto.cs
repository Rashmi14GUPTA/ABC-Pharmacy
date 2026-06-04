using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.API.DTOs
{
    public class AddMedicineRequestDto
    {
        [Required(ErrorMessage = "Medicine name is required")]
        [StringLength(100)]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Notes are required")]
        [StringLength(500)]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Expiry date is required")]
        public DateTime Expiry { get; set; } 

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a greater than 0")]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [StringLength(100)]
        public string? Brand { get; set; }
    }
}
