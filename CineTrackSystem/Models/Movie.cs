using System;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace RentalManagement.Models

{

    public class Movie

    {

        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-generate ID

        public int MovieID { get; set; }

        [Required]

        public string Title { get; set; }

        [Required]

        public string Language { get; set; }

        [Required]

        public string Genre { get; set; }

        public decimal BluRayCost { get; set; }

        public int Stock { get; set; }

        public int RentCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

    }

}
