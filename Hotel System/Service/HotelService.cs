using Hotel_System.Classes;
using Hotel_System.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Service
{
    public class HotelService
    {
        private readonly HotelDbContext _context;

        public HotelService(HotelDbContext context)
        {
            _context = context;
        }

        public void AddHotel()
        {
            Hotel hotel = new Hotel();

            Console.WriteLine("Hotel Name:");
            hotel.name = Console.ReadLine();

            Console.WriteLine("Hotel Location:");
            hotel.location = Console.ReadLine();

            Console.WriteLine("Rating:");
            hotel.Rating = Convert.ToDouble(Console.ReadLine());

            _context.Hotels.Add(hotel);
            _context.SaveChanges();
        }

        public void GetAllHotels()
        {
            var hotels = _context.Hotels
                .AsNoTracking()
                .OrderByDescending(h => h.Rating)
                .ToList();

            foreach (var h in hotels)
            {
                Console.WriteLine($"{h.id} - {h.name} - {h.location} - {h.Rating}");
            }
        }

        public void UpdateHotel()
        {
            Console.Write("Enter Hotel Id: ");
            int id = int.Parse(Console.ReadLine());

            var hotel = _context.Hotels.Find(id);

            if (hotel == null)
            {
                Console.WriteLine("Hotel Not Found");
                return;
            }

            Console.Write("New Name: ");
            hotel.name = Console.ReadLine();

            Console.Write("New Location: ");
            hotel.location = Console.ReadLine();

            Console.Write("New Rating: ");
            hotel.Rating = double.Parse(Console.ReadLine());

            _context.SaveChanges();

            Console.WriteLine("Hotel Updated");
        }


        public void DeleteHotel()
        {
            Console.Write("Enter Hotel Id: ");
            int id = int.Parse(Console.ReadLine());

            var hotel = _context.Hotels.Find(id);

            if (hotel == null)
            {
                Console.WriteLine("Hotel Not Found");
                return;
            }

            _context.Hotels.Remove(hotel);
            _context.SaveChanges();

            Console.WriteLine("Hotel Deleted");
        }

    }
}
