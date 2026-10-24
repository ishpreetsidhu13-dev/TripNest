
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TripNest.Models
{
    public class Trip
    {
        public int TripId { get; set; }

        [Required]
        public string TripName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public decimal Budget { get; set; }

        public ICollection<Destination> Destinations { get; set; }
            = new List<Destination>();
    }
}
