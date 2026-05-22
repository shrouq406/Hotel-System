using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Classes
{
    public class Hotel
    {
        public int id { get; set; }


        [Required]
        [MaxLength(100)]
        public string name { get; set; }

        [Required]
        public string location { get; set; }

        [Range(1, 5)]
        public double Rating { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();

    }
}
