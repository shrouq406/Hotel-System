using Hotel_System.Context;
using Hotel_System.Service;

namespace Hotel_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            HotelDbContext context = new HotelDbContext();

            HotelService hotelService = new HotelService(context);
            RoomService roomService = new RoomService(context);
            CustomerService customerService = new CustomerService(context);
            ReservationService reservationService = new ReservationService(context);
            ReportService reportService = new ReportService(context);

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== HOTEL RESERVATION SYSTEM =====");

                Console.WriteLine("1. Add Hotel");
                Console.WriteLine("2. Show Hotels");
                Console.WriteLine("3. Add Room");
                Console.WriteLine("4. Show Available Rooms");
                Console.WriteLine("5. Add Customer");
                Console.WriteLine("6. Show Customers");
                Console.WriteLine("7. Add Reservation");
                Console.WriteLine("8. Cancel Reservation");
                Console.WriteLine("9. Show Reservations");
                Console.WriteLine("10. Reports");
                Console.WriteLine("11. Exit");

                Console.Write("Choose: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        hotelService.AddHotel();
                        break;

                    case 2:
                        hotelService.GetAllHotels();
                        break;

                    case 3:
                        roomService.AddRoom();
                        break;

                    case 4:
                        roomService.GetAvailableRooms();
                        break;

                    case 5:
                        customerService.AddCustomer();
                        break;

                    case 6:
                        customerService.GetAllCustomers();
                        break;

                    case 7:
                        reservationService.AddReservation();
                        break;

                    case 8:
                        reservationService.CancelReservation();
                        break;

                    case 9:
                        reservationService.GetAllReservations();
                        break;

                    case 10:

                        Console.WriteLine("1. Hotels By Rating");
                        Console.WriteLine("2. Reservation Count Per Hotel");
                        Console.WriteLine("3. Highest Revenue Hotel");
                        Console.WriteLine("4. Customers With More Than 2 Reservations");
                        Console.WriteLine("5. Expensive Rooms");

                        int reportChoice = int.Parse(Console.ReadLine());

                        switch (reportChoice)
                        {
                            case 1:
                                reportService.HotelsByRating();
                                break;

                            case 2:
                                reportService.ReservationCountPerHotel();
                                break;

                            case 3:
                                reportService.HighestRevenueHotel();
                                break;

                            case 4:
                                reportService.TopCustomers();
                                break;

                            case 5:
                                reportService.ExpensiveRooms();
                                break;
                        }

                        break;

                    case 11:
                        exit = true;
                        break;
                }
            }
        }
    }
}
