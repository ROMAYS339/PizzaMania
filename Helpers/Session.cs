using PizzaMania.Models;

namespace PizzaMania.Helpers
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAuthenticated => CurrentUser != null;

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}