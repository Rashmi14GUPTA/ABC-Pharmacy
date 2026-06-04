using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.API.DTOs
{
    public class SellMedicineRequestDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
