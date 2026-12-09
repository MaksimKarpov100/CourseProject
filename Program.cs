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

            // Проверка подключения при старте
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
                MessageBox.Show("Не удалось подключиться к СУБД.\nПожалуйста, проверьте настройки подключения.", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);

                using (SettingsForm settings = new SettingsForm())
                {
                    settings.ShowDialog(); // Даем пользователю настроить подключение
                }

                // После закрытия настроек проверяем еще раз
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
                    MessageBox.Show("Подключение так и не было настроено. Выход из программы.", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return; // Выходим, если так и не подключились
                }
            }

            Application.Run(new LoginForm());
        }
    }
}