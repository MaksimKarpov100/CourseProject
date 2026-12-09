using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardGame_Store
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DbConfig.Load();

            // Проверка подключения к СУБД при старте (Задание 01)
            bool isConnected = false;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConfig.BuildConnectionString()))
                {
                    conn.Open();
                    isConnected = true;
                }
            }
            catch
            {
                isConnected = false;
            }

            if (!isConnected)
            {
                MessageBox.Show("Не удалось подключиться к СУБД.\nПожалуйста, настройте строку подключения.", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);

                using (SettingsForm settings = new SettingsForm())
                {
                    settings.ShowDialog();
                }

                // Повторная проверка после закрытия формы настроек
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(DbConfig.BuildConnectionString()))
                    {
                        conn.Open();
                        isConnected = true;
                    }
                }
                catch
                {
                    MessageBox.Show("Подключение так и не было настроено. Выход.", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }

            Application.Run(new LoginForm());
        }
    }
}