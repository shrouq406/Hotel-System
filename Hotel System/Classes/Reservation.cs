using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Classes
{
    public class Reservation
    {
        public int iD { get; set; }
        public DateTime CheckInDate { get; set; } = DateTime.Now;
        public DateTime CheckOutDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public int CustomerId { get; set; }
        public int RoomId { get; set; }

        [Required]
        public string Status { get; set; }

        public Customer customer { get; set; }
        public Room Room { get; set; }

    }
}
