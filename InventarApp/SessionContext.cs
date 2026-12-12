using InventarApp.Entities;

namespace InventarApp
{
    public static class SessionContext
    {
        public static User CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
    }
}
