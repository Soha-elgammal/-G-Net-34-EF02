using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public Address Address { get; set; }
        public Address AddressId { get; set; }

        public Badge Badge { get; set; }

        public List<Registration> Registrations { get; set; }
    }
}
