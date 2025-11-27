using System;

namespace PTITJS.PharmacyManagement.Application.Dtos
{
    public class MedicineDto : BaseDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        // public DateTime CreatedAt { get; set; }
        // public int? CreatedById { get; set; }
    }
}
