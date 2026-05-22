# Hotel Reservation Management System

A complete Hotel Reservation Management System built using **C#**, **Entity Framework Core**, **LINQ**, and **SQL Server** with the **Code First** approach.

---

# Features

## Hotel Management
- Add Hotel
- Update Hotel
- Delete Hotel
- View All Hotels

## Room Management
- Add Room
- Update Room
- Delete Room
- View Available Rooms

## Customer Management
- Add Customer
- Update Customer
- Delete Customer
- View Customers

## Reservation Management
- Create Reservation
- Cancel Reservation
- Prevent Double Booking
- Automatic Total Price Calculation
- Validate Reservation Dates

---

# Technologies Used

- C#
- .NET Console Application
- Entity Framework Core
- SQL Server
- LINQ
- EF Core Code First

---

# Project Structure

```text
HotelReservationSystem
│
├── Models
│   ├── Hotel.cs
│   ├── Room.cs
│   ├── Customer.cs
│   └── Reservation.cs
│
├── Data
│   └── HotelDbContext.cs
│
├── Services
│   ├── HotelService.cs
│   ├── RoomService.cs
│   ├── CustomerService.cs
│   ├── ReservationService.cs
│   └── ReportService.cs
│
├── Program.cs
│
└── Migrations
```

---

# Database Relationships

- One Hotel has many Rooms
- One Room has many Reservations
- One Customer has many Reservations

---

# Business Logic

## Reservation Validation
- Prevents booking a room that is already reserved during the same date range.
- Prevents invalid check-in/check-out dates.

## Automatic Price Calculation
Total price is calculated automatically:

```csharp
TotalPrice = NumberOfNights * PricePerNight
```

## Reservation Cancellation
- Changes reservation status to `Cancelled`
- Updates room availability

---

# LINQ Queries Implemented

- Get all reservations with customer and hotel details
- Get hotels ordered by rating
- Get available rooms only
- Get total reservations per hotel
- Get highest revenue hotel
- Get customers with more than 2 reservations
- Get rooms with price above average

---

# EF Core Concepts Used

- Code First Approach
- DbContext
- Navigation Properties
- Relationships
- Include() & ThenInclude()
- AsNoTracking()
- Data Annotations Validation
- Migrations

---

# Setup Instructions

## 1. Clone Repository

```bash
git clone https://github.com/your-username/HotelReservationSystem.git
```

---

## 2. Install Packages

Open Package Manager Console and run:

```powershell
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
```

---

## 3. Create Database

Run migrations:

```powershell
Add-Migration InitialCreate
Update-Database
```

---

# Example Menu

```text
1. Add Hotel
2. Show Hotels
3. Add Room
4. Show Available Rooms
5. Add Customer
6. Show Customers
7. Add Reservation
8. Cancel Reservation
9. Show Reservations
10. Reports
11. Exit
```

---

# Validation Used

- Required Fields
- Email Validation
- Phone Validation
- Range Validation
- Date Validation

---

# Important Notes

- No Raw SQL Queries used
- LINQ only
- Clean architecture using Services Layer
- Uses EF Core relationships correctly

---

# Future Improvements

- Authentication & Authorization
- Admin Dashboard
- ASP.NET Core MVC/Web API version
- Online Payment Integration
- Search & Filtering
- Unit Testing

---

# Author

Shrouq Ramadan

```
