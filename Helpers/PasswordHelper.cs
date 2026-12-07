using System.Security.Cryptography;
using System.Text;

namespace BoardGame_Store
{
    // Хелпер для безопасности паролей
    public static class PasswordHelper
    {
        // Хэшируем пароль алгоритмом SHA-256
        public static string GetHash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();

                // Переводим байты в шестнадцатеричную строку
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        // Проверяем, совпадает ли введенный пароль с хэшем в БД
        public static bool CheckPassword(string password, string hashFromDb)
        {
            string hash = GetHash(password);
            return hash == hashFromDb;
        }
    }
}