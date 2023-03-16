using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public static class AddressAssembler
    {
        public static string constructAddress(string? streetName, string? city, string? state, string? country, string? zipcode)
        {
            StringBuilder address = new StringBuilder();

            if (!string.IsNullOrEmpty(streetName))
            {
                address.Append(streetName);
            }

            if (!string.IsNullOrEmpty(zipcode))
            {
                address.Append($", {zipcode}");
            }

            if (!string.IsNullOrEmpty(city))
            {
                address.Append($", {city}");
            }

            if (!string.IsNullOrEmpty(state))
            {
                address.Append($", {state}");
            }

            if (!string.IsNullOrEmpty(country))
            {
                address.Append($", {country}");
            }

            return address.ToString();
        }
    }
}
