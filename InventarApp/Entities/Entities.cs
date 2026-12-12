using System;

namespace InventarApp.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class Item
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string SerialNumber { get; set; }
        public int CategoryId { get; set; }
        public DateTime? PurchaseDate { get; set; }

        public string CategoryName { get; set; }
        public string AvailabilityStatus { get; set; }
        public string DisplayText => $"{ItemName}  [{SerialNumber}]";
    }

    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public int ActiveItemCount { get; set; }
        public string DisplayText => $"{FullName} — {Department}";
    }

    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int ItemId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public string ItemName { get; set; }
        public string SerialNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Status => ReturnDate == null ? "● İstifadədədir" : "✓ Təhvil verilib";
    }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
