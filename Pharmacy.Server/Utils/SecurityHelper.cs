using System.Security.Cryptography;
using System.Text;

namespace Pharmacy.Server.Utils
{
    // Класс для обработки паролей
    public static class SecurityHelper
    {
        
    /// <summary>
    /// Генерирует SHA256 хэш пароля без соли.
    /// Результат форматируется в верхний регистр (X2) для совпадения с БД.
    /// </summary>
    public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }

            using (var sha256 = SHA256.Create())
            {
                // 1. Преобразуем строку в байты (используем UTF8)
                var bytes = Encoding.UTF8.GetBytes(password);

                // 2. Вычисляем хэш
                var hash = sha256.ComputeHash(bytes);

                // 3. Форматируем хэш в строку HEX
                var sb = new StringBuilder();
                foreach (var b in hash)
                {
                    // X2 гарантирует верхний регистр и два символа для каждого байта
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }


        // Метод для проверки пароля
        // Сравнивает предоставленный пароль (textPassword) с хэшем из БД (hashedPassword)
        public static bool VerifyPassword(string textPassword, string hashedPassword)
        {
            if (string.IsNullOrEmpty(textPassword) || string.IsNullOrEmpty(hashedPassword))
            {
                return false;
            }

            // Хэшируем предоставленный пароль (textPassword)
            var hashOfInput = HashPassword(textPassword);

            // Сравниваем полученный хэш с хэшем, хранящимся в БД
            // Используем сравнение без учета регистра, т.к. хэш в БД может быть разных форматов.
            return StringComparer.OrdinalIgnoreCase.Equals(hashOfInput, hashedPassword);
        }
    }
}