using System.Text.RegularExpressions;

namespace BoardGame_Store
{
    // Класс для валидации вводимых данных
    public static class ValidationHelper
    {
        // Проверка только на русские буквы, пробелы и дефис (для ФИО)
        public static bool IsRussianText(string text)
        {
            return Regex.IsMatch(text, @"^[А-Яа-яЁё\s\-]+$");
        }

        // Проверка, что в строке только цифры
        public static bool IsDigitsOnly(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        // Делает заглавной первую букву каждого слова
        public static string CapitalizeWords(string text)
        {
            if (string.IsNullOrEmpty(text) == true)
            {
                return text;
            }

            char[] chars = text.ToCharArray();
            bool isNewWord = true;

            for (int i = 0; i < chars.Length; i++)
            {
                if (isNewWord == true && char.IsLetter(chars[i]) == true)
                {
                    chars[i] = char.ToUpper(chars[i]);
                    isNewWord = false;
                }
                else if (chars[i] == ' ' || chars[i] == '-')
                {
                    isNewWord = true; // Следующая буква будет заглавной
                }
            }

            return new string(chars);
        }

        // Делает заглавной только первую букву всей строки
        public static string CapitalizeFirstLetter(string text)
        {
            if (string.IsNullOrEmpty(text) == true)
            {
                return text;
            }

            if (text.Length == 1)
            {
                return text.ToUpper();
            }

            return char.ToUpper(text[0]) + text.Substring(1);
        }

        // Валидация названия игры (разрешены англ/рус буквы, цифры, пробел, дефис)
        public static bool IsValidGameTitle(string text)
        {
            if (string.IsNullOrWhiteSpace(text) == true)
            {
                return false;
            }

            return Regex.IsMatch(text, @"^[A-Za-zА-Яа-яЁё0-9\s\-]+$");
        }
    }
}