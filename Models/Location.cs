using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PantryTracker.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<InventoryItem>? InventoryItems { get; set; }
    }
}

