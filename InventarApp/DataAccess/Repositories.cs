using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using InventarApp.Entities;

namespace InventarApp.DataAccess
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        void Add(string categoryName);
        void Delete(int categoryId);
    }

    public class CategoryRepository : ICategoryRepository
    {
        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Category { CategoryId = (int)r["CategoryId"], CategoryName = r["CategoryName"] as string });
            }
            return list;
        }

        public void Add(string categoryName)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("INSERT INTO Categories (CategoryName) VALUES (@name)", conn))
            {
                cmd.Parameters.AddWithValue("@name", categoryName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int categoryId)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", categoryId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public interface IItemRepository
    {
        List<Item> GetAll();
        List<Item> Search(string keyword);
        Item GetById(int id);
        int Add(Item item);
        void Update(Item item);
        void Delete(int id);
    }

    public class ItemRepository : IItemRepository
    {
        private const string SelectSql =
            "SELECT i.ItemId, i.ItemName, i.SerialNumber, i.CategoryId, i.PurchaseDate, c.CategoryName, " +
            "CASE WHEN EXISTS (SELECT 1 FROM Assignments a WHERE a.ItemId = i.ItemId AND a.ReturnDate IS NULL) " +
            "THEN N'İstifadədədir' ELSE N'Anbarda (Boş)' END AS AvailabilityStatus " +
            "FROM Items i INNER JOIN Categories c ON i.CategoryId = c.CategoryId ";

        public List<Item> GetAll()
        {
            var list = new List<Item>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "ORDER BY i.ItemId DESC", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public List<Item> Search(string keyword)
        {
            var list = new List<Item>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE i.ItemName LIKE @kw OR i.SerialNumber LIKE @kw OR c.CategoryName LIKE @kw ORDER BY i.ItemId DESC", conn))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Item GetById(int id)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE i.ItemId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int Add(Item item)
        {
            const string sql =
                "INSERT INTO Items (ItemName, SerialNumber, CategoryId, PurchaseDate) " +
                "VALUES (@name, @sn, @cid, @pdate); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", item.ItemName);
                cmd.Parameters.AddWithValue("@sn", item.SerialNumber);
                cmd.Parameters.AddWithValue("@cid", item.CategoryId);
                cmd.Parameters.AddWithValue("@pdate", (object)item.PurchaseDate ?? DBNull.Value);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Item item)
        {
            const string sql =
                "UPDATE Items SET ItemName = @name, SerialNumber = @sn, CategoryId = @cid, PurchaseDate = @pdate WHERE ItemId = @id";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", item.ItemId);
                cmd.Parameters.AddWithValue("@name", item.ItemName);
                cmd.Parameters.AddWithValue("@sn", item.SerialNumber);
                cmd.Parameters.AddWithValue("@cid", item.CategoryId);
                cmd.Parameters.AddWithValue("@pdate", (object)item.PurchaseDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Items WHERE ItemId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Item Map(SqlDataReader r)
        {
            return new Item
            {
                ItemId = (int)r["ItemId"],
                ItemName = r["ItemName"] as string,
                SerialNumber = r["SerialNumber"] as string,
                CategoryId = (int)r["CategoryId"],
                PurchaseDate = r["PurchaseDate"] as DateTime?,
                CategoryName = r["CategoryName"] as string,
                AvailabilityStatus = r["AvailabilityStatus"] as string
            };
        }
    }

    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        List<Employee> Search(string keyword);
        Employee GetById(int id);
        void Add(Employee emp);
        void Update(Employee emp);
        void Delete(int id);
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        private const string SelectSql =
            "SELECT e.EmployeeId, e.FullName, e.Department, e.Email, " +
            "(SELECT COUNT(*) FROM Assignments a WHERE a.EmployeeId = e.EmployeeId AND a.ReturnDate IS NULL) AS ActiveItemCount " +
            "FROM Employees e ";

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "ORDER BY e.FullName", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public List<Employee> Search(string keyword)
        {
            var list = new List<Employee>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE e.FullName LIKE @kw OR e.Department LIKE @kw OR e.Email LIKE @kw ORDER BY e.FullName", conn))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Employee GetById(int id)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE e.EmployeeId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public void Add(Employee emp)
        {
            const string sql = "INSERT INTO Employees (FullName, Department, Email) VALUES (@name, @dept, @email)";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", emp.FullName);
                cmd.Parameters.AddWithValue("@dept", emp.Department);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Employee emp)
        {
            const string sql = "UPDATE Employees SET FullName = @name, Department = @dept, Email = @email WHERE EmployeeId = @id";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", emp.EmployeeId);
                cmd.Parameters.AddWithValue("@name", emp.FullName);
                cmd.Parameters.AddWithValue("@dept", emp.Department);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Employee Map(SqlDataReader r)
        {
            return new Employee
            {
                EmployeeId = (int)r["EmployeeId"],
                FullName = r["FullName"] as string,
                Department = r["Department"] as string,
                Email = r["Email"] as string,
                ActiveItemCount = (int)r["ActiveItemCount"]
            };
        }
    }

    public interface IAssignmentRepository
    {
        List<Assignment> GetAllWithDetails();
        List<Assignment> GetFiltered(string statusFilter, string keyword);
        Assignment GetActiveAssignmentByItem(int itemId);
        int GetActiveCountByEmployee(int employeeId);
        int Add(Assignment assignment);
        void ReturnItem(int assignmentId, DateTime returnDate);
    }

    public class AssignmentRepository : IAssignmentRepository
    {
        private const string SelectSql =
            "SELECT a.AssignmentId, a.ItemId, a.EmployeeId, a.AssignedDate, a.ReturnDate, " +
            "i.ItemName, i.SerialNumber, e.FullName AS EmployeeName " +
            "FROM Assignments a " +
            "INNER JOIN Items i ON a.ItemId = i.ItemId " +
            "INNER JOIN Employees e ON a.EmployeeId = e.EmployeeId ";

        public List<Assignment> GetAllWithDetails()
        {
            var list = new List<Assignment>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "ORDER BY a.AssignmentId DESC", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public List<Assignment> GetFiltered(string statusFilter, string keyword)
        {
            var list = new List<Assignment>();
            string where = "WHERE 1=1 ";
            if (statusFilter == "İstifadədədir") where += "AND a.ReturnDate IS NULL ";
            else if (statusFilter == "Təhvil verilib") where += "AND a.ReturnDate IS NOT NULL ";

            if (!string.IsNullOrWhiteSpace(keyword))
                where += "AND (i.ItemName LIKE @kw OR i.SerialNumber LIKE @kw OR e.FullName LIKE @kw) ";

            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + where + "ORDER BY a.AssignmentId DESC", conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Assignment GetActiveAssignmentByItem(int itemId)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE a.ItemId = @iid AND a.ReturnDate IS NULL", conn))
            {
                cmd.Parameters.AddWithValue("@iid", itemId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int GetActiveCountByEmployee(int employeeId)
        {
            const string sql = "SELECT COUNT(*) FROM Assignments WHERE EmployeeId = @eid AND ReturnDate IS NULL";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eid", employeeId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public int Add(Assignment a)
        {
            const string sql =
                "INSERT INTO Assignments (ItemId, EmployeeId, AssignedDate, ReturnDate) " +
                "VALUES (@iid, @eid, @adate, NULL); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@iid", a.ItemId);
                cmd.Parameters.AddWithValue("@eid", a.EmployeeId);
                cmd.Parameters.AddWithValue("@adate", a.AssignedDate);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void ReturnItem(int assignmentId, DateTime returnDate)
        {
            const string sql = "UPDATE Assignments SET ReturnDate = @rdate WHERE AssignmentId = @id AND ReturnDate IS NULL";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@rdate", returnDate);
                cmd.Parameters.AddWithValue("@id", assignmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Assignment Map(SqlDataReader r)
        {
            return new Assignment
            {
                AssignmentId = (int)r["AssignmentId"],
                ItemId = (int)r["ItemId"],
                EmployeeId = (int)r["EmployeeId"],
                AssignedDate = (DateTime)r["AssignedDate"],
                ReturnDate = r["ReturnDate"] as DateTime?,
                ItemName = r["ItemName"] as string,
                SerialNumber = r["SerialNumber"] as string,
                EmployeeName = r["EmployeeName"] as string
            };
        }
    }

    public interface IUserRepository
    {
        User Authenticate(string username, string password);
        List<User> GetAll();
        void Add(User user);
        void Delete(int userId);
    }

    public class UserRepository : IUserRepository
    {
        public User Authenticate(string username, string password)
        {
            const string sql = "SELECT UserId, Username, PasswordHash, FullName, Role FROM Users WHERE Username = @u AND PasswordHash = @p";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new User
                        {
                            UserId = (int)r["UserId"],
                            Username = r["Username"] as string,
                            PasswordHash = r["PasswordHash"] as string,
                            FullName = r["FullName"] as string,
                            Role = r["Role"] as string
                        };
                    }
                }
            }
            return null;
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("SELECT UserId, Username, PasswordHash, FullName, Role FROM Users ORDER BY UserId", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new User
                        {
                            UserId = (int)r["UserId"],
                            Username = r["Username"] as string,
                            PasswordHash = r["PasswordHash"] as string,
                            FullName = r["FullName"] as string,
                            Role = r["Role"] as string
                        });
                    }
                }
            }
            return list;
        }

        public void Add(User user)
        {
            const string sql = "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@u, @p, @f, @r)";
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", user.Username);
                cmd.Parameters.AddWithValue("@p", user.PasswordHash);
                cmd.Parameters.AddWithValue("@f", user.FullName);
                cmd.Parameters.AddWithValue("@r", user.Role);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int userId)
        {
            using (var conn = InventoryDb.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Users WHERE UserId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
