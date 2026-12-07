using System.Windows.Forms;

namespace BoardGame_Store
{
    // Утилита для быстрого вывода сообщений, чтобы не писать MessageBox каждый раз
    public static class MessageHelper
    {
        // Информационное сообщение
        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Ошибка
        public static void ShowError(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Предупреждение
        public static void ShowWarning(string text)
        {
            MessageBox.Show(text, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Запрос подтверждения (Да/Нет)
        public static bool AskConfirm(string text)
        {
            DialogResult result = MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }
    }
}