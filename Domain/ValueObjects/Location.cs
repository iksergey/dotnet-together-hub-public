using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ValueObjects
{
    public record Location
    {
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;

        private Location(string city, string street)
        {
            City = city;
            Street = street;
        }

        public static Location Of(string city, string street)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(street);
            ArgumentException.ThrowIfNullOrWhiteSpace(city);

            return new Location(city, street);
        }
    }
}
