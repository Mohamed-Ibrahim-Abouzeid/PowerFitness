using System.ComponentModel.DataAnnotations;

namespace PowerFitness.Models
{
    public class Plan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int DurationInDays { get; set; }

        [Required]
        [StringLength(100)]
        public string? Description { get; set; }

        [Required]
        public bool isActive { get; set; } = false;
    }
}
