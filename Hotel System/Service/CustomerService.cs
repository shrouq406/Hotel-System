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
    public class CustomerService
    {
        private readonly HotelDbContext _context;

        public CustomerService(HotelDbContext context)
        {
            _context = context;
        }

        public void AddCustomer()
        {
            Customer customer = new Customer();

            Console.Write("Name: ");
            customer.name = Console.ReadLine();

            Console.Write("Email: ");
            customer.Email = Console.ReadLine();

            Console.Write("Phone: ");
            customer.Phone = Console.ReadLine();

            _context.Customers.Add(customer);
            _context.SaveChanges();

            Console.WriteLine("Customer Added");
        }

        public void GetAllCustomers()
        {
            var customers = _context.Customers
                .AsNoTracking()
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"{c.ID} - {c.name} - {c.Email}");
            }
        }

        public void UpdateCustomer()
        {
            Console.Write("Customer Id: ");
            int id = int.Parse(Console.ReadLine());

            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                Console.WriteLine("Customer Not Found");
                return;
            }

            Console.Write("New Name: ");
            customer.name = Console.ReadLine();

            Console.Write("New Email: ");
            customer.Email = Console.ReadLine();

            Console.Write("New Phone: ");
            customer.Phone = Console.ReadLine();

            _context.SaveChanges();

            Console.WriteLine("Customer Updated");
        }

        public void DeleteCustomer()
        {
            Console.Write("Customer Id: ");
            int id = int.Parse(Console.ReadLine());

            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                Console.WriteLine("Customer Not Found");
                return;
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            Console.WriteLine("Customer Deleted");
        }


    }
}
