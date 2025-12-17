using System;

namespace PTITJS.PharmacyManagement.Application.Dtos
{
    public class MedicineDto
    {
        // public string Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
