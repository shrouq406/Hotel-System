using Hotel_System.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_System.Service
{
    public class ReportService
    {
        private readonly HotelDbContext _context;

        public ReportService(HotelDbContext context)
        {
            _context = context;
        }

        // Hotels ordered by rating
        public void HotelsByRating()
        {
            var hotels = _context.Hotels
                .OrderByDescending(h => h.Rating)
                .ToList();

            foreach (var h in hotels)
            {
                Console.WriteLine($"{h.name} - {h.Rating}");
            }
        }

        // Total reservations for each hotel
        public void ReservationCountPerHotel()
        {
            var data = _context.Reservations
                .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
                .GroupBy(r => r.Room.Hotel.name)
                .Select(g => new
                {
                    Hotel = g.Key,
                    Count = g.Count()
                })
                .ToList();

            foreach (var item in data)
            {
                Console.WriteLine($"{item.Hotel} : {item.Count}");
            }
        }

        // Highest revenue hotel
        public void HighestRevenueHotel()
        {
            var hotel = _context.Reservations
                .Include(r => r.Room)
                .ThenInclude(r => r.Hotel)
                .GroupBy(r => r.Room.Hotel.name)
                .Select(g => new
                {
                    Hotel = g.Key,
                    Revenue = g.Sum(r => r.TotalPrice)
                })
                .OrderByDescending(x => x.Revenue)
                .FirstOrDefault();

            Console.WriteLine(
                $"Highest Revenue Hotel: {hotel.Hotel}");
        }

        // Customers with more than 2 reservations
        public void TopCustomers()
        {
            var customers = _context.Customers
                .Where(c => c.Reservations.Count > 2)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine(c.name);
            }
        }

        // Rooms with price > average
        public void ExpensiveRooms()
        {
            var avg = _context.Rooms
                .Average(r => r.PriceNight);

            var rooms = _context.Rooms
                .Where(r => r.PriceNight > avg)
                .ToList();

            foreach (var r in rooms)
            {
                Console.WriteLine(
                    $"{r.RoomNum} - {r.PriceNight}");
            }
        }
    }
}
