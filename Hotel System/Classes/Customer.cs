using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Classes
{
    public class Customer
    {
        public int ID { get; set; }
        public string name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}
