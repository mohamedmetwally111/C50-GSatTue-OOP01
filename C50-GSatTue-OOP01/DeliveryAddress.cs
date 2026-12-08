using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSatTue_OOP01
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;
        public DeliveryAddress(string city, string street, int BuildingNumber)
        {
            this.city = city;
            this.street = street;
            this.BuildingNumber = BuildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{city}, {street}, Building No: {BuildingNumber}";
        }

    }
}
