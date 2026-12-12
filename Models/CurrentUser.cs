using System.Collections.Generic;

namespace BoardGame_Store
{
    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static Dictionary<string, Dictionary<string, bool>> Permissions = new Dictionary<string, Dictionary<string, bool>>();

        public static bool HasPermission(string form, string action)
        {
            if (Role == "Администратор") return true; // Админ может всё (в пределах своих вкладок)

            if (Permissions.ContainsKey(form) && Permissions[form].ContainsKey(action))
                return Permissions[form][action];

            return false;
        }
    }
}