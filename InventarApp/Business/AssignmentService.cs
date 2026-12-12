using System;
using System.Collections.Generic;
using InventarApp.DataAccess;
using InventarApp.Entities;

namespace InventarApp.Business
{
    public class AssignmentService
    {
        private readonly IAssignmentRepository _assignments;
        private readonly IItemRepository _items;
        private readonly IEmployeeRepository _employees;

        public AssignmentService(
            IAssignmentRepository assignments,
            IItemRepository items,
            IEmployeeRepository employees)
        {
            _assignments = assignments;
            _items = items;
            _employees = employees;
        }

        public List<Assignment> GetAllWithDetails() => _assignments.GetAllWithDetails();

        public int GetActiveCountByEmployee(int employeeId)
        {
            if (employeeId <= 0)
                throw new BusinessException("Zəhmət olmasa əməkdaş seçin.");
            return _assignments.GetActiveCountByEmployee(employeeId);
        }

        public void AssignItem(int itemId, int employeeId)
        {
            if (itemId <= 0)
                throw new BusinessException("İnventar seçilməyib.");
            if (employeeId <= 0)
                throw new BusinessException("Əməkdaş seçilməyib.");

            if (_items.GetById(itemId) == null)
                throw new BusinessException("Seçilən inventar bazada tapılmadı.");
            if (_employees.GetById(employeeId) == null)
                throw new BusinessException("Seçilən əməkdaş bazada tapılmadı.");

            var activeItem = _assignments.GetActiveAssignmentByItem(itemId);
            if (activeItem != null)
                throw new BusinessException($"Bu inventar artıq '{activeItem.EmployeeName}' adlı əməkdaşın istifadəsindədir!");

            int activeCount = _assignments.GetActiveCountByEmployee(employeeId);
            if (activeCount >= 3)
                throw new BusinessException("Bu əməkdaşın üzərində artıq maksimum limit olan 3 aktiv inventar var. Yeni avadanlıq üçün əvvəlkilərdən birini təhvil verməlidir.");

            var assignment = new Assignment
            {
                ItemId = itemId,
                EmployeeId = employeeId,
                AssignedDate = DateTime.Now,
                ReturnDate = null
            };

            _assignments.Add(assignment);
        }

        public void ReturnItem(int assignmentId)
        {
            if (assignmentId <= 0)
                throw new BusinessException("Təhvil almaq üçün cədvəldən qeyd sətri seçin.");

            _assignments.ReturnItem(assignmentId, DateTime.Now);
        }
    }

    public class InventoryManagementService
    {
        private readonly IItemRepository _itemRepo = new ItemRepository();
        private readonly IEmployeeRepository _empRepo = new EmployeeRepository();
        private readonly IUserRepository _userRepo = new UserRepository();

        public void SaveItem(Item item, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(item.ItemName))
                throw new BusinessException("İnventarın adı boş ola bilməz.");
            if (string.IsNullOrWhiteSpace(item.SerialNumber))
                throw new BusinessException("Seriya nömrəsi (Serial Number) mütləq daxil edilməlidir.");
            if (item.CategoryId <= 0)
                throw new BusinessException("Kateqoriya seçilməlidir.");

            if (isNew) _itemRepo.Add(item);
            else _itemRepo.Update(item);
        }

        public void SaveEmployee(Employee emp, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(emp.FullName))
                throw new BusinessException("Əməkdaşın adı və soyadı boş ola bilməz.");
            if (string.IsNullOrWhiteSpace(emp.Department))
                throw new BusinessException("Şöbə adı daxil edilməlidir.");
            if (string.IsNullOrWhiteSpace(emp.Email) || !emp.Email.Contains("@"))
                throw new BusinessException("Düzgün korporativ e-poçt ünvanı daxil edin.");

            if (isNew) _empRepo.Add(emp);
            else _empRepo.Update(emp);
        }

        public void CreateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length < 3)
                throw new BusinessException("İstifadəçi adı minimum 3 simvol olmalıdır.");
            if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length < 4)
                throw new BusinessException("Şifrə minimum 4 simvol olmalıdır.");
            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new BusinessException("Ad və soyad daxil edilməlidir.");

            _userRepo.Add(user);
        }
    }
}
