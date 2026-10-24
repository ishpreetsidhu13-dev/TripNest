
using System;
using System.ComponentModel.DataAnnotations;

namespace TripNest.Models
{
    public class Destination
    {
        public int DestinationId { get; set; }

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime ArrivalDate { get; set; }

        public string Activities { get; set; } = string.Empty;

        public int TripId { get; set; }

        public Trip Trip { get; set; } = null!;
    }
}
