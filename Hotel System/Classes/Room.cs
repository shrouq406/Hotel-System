using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Classes
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNum { get; set; }
        public decimal PriceNight { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
        public int HotelId { get; set; }

        public Hotel Hotel { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}
