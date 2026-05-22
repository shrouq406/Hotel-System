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
    public class ReservationService
    {
        private readonly HotelDbContext _context;

        public ReservationService(HotelDbContext context)
        {
            _context = context;
        }

        public void AddReservation()
        {
            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.Write("Room Id: ");
            int roomId = int.Parse(Console.ReadLine());

            Console.Write("Check In Date: ");
            DateTime checkIn = DateTime.Parse(Console.ReadLine());

            Console.Write("Check Out Date: ");
            DateTime checkOut = DateTime.Parse(Console.ReadLine());

            // Validate dates
            if (checkOut <= checkIn)
            {
                Console.WriteLine("Invalid Dates");
                return;
            }

            var room = _context.Rooms.Find(roomId);

            if (room == null)
            {
                Console.WriteLine("Room Not Found");
                return;
            }

            // Check overlapping reservations
            bool isBooked = _context.Reservations.Any(r =>
                r.RoomId == roomId &&
                r.Status == "Active" &&
                checkIn < r.CheckOutDate &&
                checkOut > r.CheckInDate);

            if (isBooked)
            {
                Console.WriteLine("Room Already Booked");
                return;
            }

            int nights = (checkOut - checkIn).Days;

            decimal totalPrice = nights * room.PriceNight;

            Reservation reservation = new Reservation
            {
                CustomerId = customerId,
                RoomId = roomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                TotalPrice = totalPrice,
                Status = "Active"
            };

            room.IsAvailable = false;

            _context.Reservations.Add(reservation);

            _context.SaveChanges();

            Console.WriteLine("Reservation Added Successfully");
        }

        public void CancelReservation()
        {
            Console.Write("Reservation Id: ");
            int id = int.Parse(Console.ReadLine());

            var reservation = _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefault(r => r.iD == id);

            if (reservation == null)
            {
                Console.WriteLine("Reservation Not Found");
                return;
            }

            reservation.Status = "Cancelled";

            reservation.Room.IsAvailable = true;

            _context.SaveChanges();

            Console.WriteLine("Reservation Cancelled");
        }

        public void GetAllReservations()
        {
            var reservations = _context.Reservations
                .Include(r => r.customer)
                .Include(r => r.Room)
                .ThenInclude(room => room.Hotel)
                .AsNoTracking()
                .ToList();

            foreach (var r in reservations)
            {
                Console.WriteLine(
                    $"Reservation Id: {r.iD}");
                Console.WriteLine(
                    $"Customer: {r.customer.name}");
                Console.WriteLine(
                    $"Hotel: {r.Room.Hotel.name}");
                Console.WriteLine(
                    $"Room: {r.Room.RoomNum}");
                Console.WriteLine(
                    $"Total Price: {r.TotalPrice}");
                Console.WriteLine(
                    $"Status: {r.Status}");
                Console.WriteLine("--------------------------------");
            }
        }
    }
}
