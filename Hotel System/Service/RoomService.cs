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
    public class RoomService
    {
        private readonly HotelDbContext _context;

        public RoomService(HotelDbContext context)
        {
            _context = context;
        }

        public void AddRoom()
        {
            Room room = new Room();

            Console.Write("Room Number: ");
            room.RoomNum = Console.ReadLine();

            Console.Write("Price Per Night: ");
            room.PriceNight = decimal.Parse(Console.ReadLine());

            Console.Write("Capacity: ");
            room.Capacity = int.Parse(Console.ReadLine());

            Console.Write("Hotel Id: ");
            room.HotelId = int.Parse(Console.ReadLine());

            room.IsAvailable = true;

            _context.Rooms.Add(room);
            _context.SaveChanges();

            Console.WriteLine("Room Added");
        }

        public void GetAvailableRooms()
        {
            var rooms = _context.Rooms
                .Include(r => r.Hotel)
                .Where(r => r.IsAvailable)
                .AsNoTracking()
                .ToList();

            foreach (var r in rooms)
            {
                Console.WriteLine(
                    $"{r.Id} - Room {r.RoomNum} - {r.Hotel.name} - {r.PriceNight}");
            }
        }

        public void UpdateRoom()
        {
            Console.Write("Room Id: ");
            int id = int.Parse(Console.ReadLine());

            var room = _context.Rooms.Find(id);

            if (room == null)
            {
                Console.WriteLine("Room Not Found");
                return;
            }

            Console.Write("New Price: ");
            room.PriceNight = decimal.Parse(Console.ReadLine());

            Console.Write("New Capacity: ");
            room.Capacity = int.Parse(Console.ReadLine());

            _context.SaveChanges();

            Console.WriteLine("Room Updated");
        }

        public void DeleteRoom()
        {
            Console.Write("Room Id: ");
            int id = int.Parse(Console.ReadLine());

            var room = _context.Rooms.Find(id);

            if (room == null)
            {
                Console.WriteLine("Room Not Found");
                return;
            }

            _context.Rooms.Remove(room);
            _context.SaveChanges();

            Console.WriteLine("Room Deleted");
        }
    }
}
