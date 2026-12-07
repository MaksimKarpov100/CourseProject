using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardGame_Store
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();

            txtServer.Text = DbConfig.Server;
            nudPort.Value = DbConfig.Port;
            txtDatabase.Text = DbConfig.Database;
            txtUser.Text = DbConfig.User;
            txtPassword.Text = DbConfig.Password;
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
            }
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                Color.FromArgb(220, 220, 220), ButtonBorderStyle.Solid);
        }

        private void btnBrowseSql_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "SQL файлы (*.sql)|*.sql";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtImportPath.Text = ofd.FileName;
            }
        }



        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "Server=" + txtServer.Text.Trim() + ";" +
                                          "Port=" + (int)nudPort.Value + ";" +
                                          "Uid=" + txtUser.Text.Trim() + ";" +
                                          "Pwd=" + txtPassword.Text + ";" +
                                          "CharSet=utf8mb4;" +
                                          "AllowPublicKeyRetrieval=True;";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                }

                MessageHelper.ShowInfo("Подключение к серверу MySQL успешно!");
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка подключения:\n" + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DbConfig.Server = txtServer.Text.Trim();
            DbConfig.Port = (int)nudPort.Value;
            DbConfig.Database = txtDatabase.Text.Trim();
            DbConfig.User = txtUser.Text.Trim();
            DbConfig.Password = txtPassword.Text;

            DbConfig.Save();

            string infoMessage = "";
            infoMessage = infoMessage + "Настройки сохранены\n";
            infoMessage = infoMessage + "Сервер: " + DbConfig.Server + "\n";
            infoMessage = infoMessage + "База: " + DbConfig.Database + "\n";
            infoMessage = infoMessage + "Пользователь: " + DbConfig.User;

            MessageHelper.ShowInfo(infoMessage);
        }

        private void btnImportSql_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "SQL файлы (*.sql)|*.sql";
            ofd.Title = "Выберите файл database.sql";

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                Cursor = Cursors.WaitCursor;

                // 1. Подключаемся к серверу без указания базы данных
                string serverConn = "Server=" + txtServer.Text.Trim() + ";Port=" + (int)nudPort.Value +
                                    ";Uid=" + txtUser.Text.Trim() + ";Pwd=" + txtPassword.Text +
                                    ";CharSet=utf8mb4;AllowPublicKeyRetrieval=True;";

                using (MySqlConnection conn = new MySqlConnection(serverConn))
                {
                    conn.Open();

                    // 2. Создаем базу данных, если её нет (с именем, которое ввел пользователь!)
                    string dbName = txtDatabase.Text.Trim();
                    MySqlCommand cmdCreateDb = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", conn);
                    cmdCreateDb.ExecuteNonQuery();

                    // 3. Переключаемся на эту базу
                    conn.ChangeDatabase(dbName);

                    // 4. Читаем и выполняем SQL-скрипт с таблицами
                    string sqlScript = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                    MySqlScript script = new MySqlScript(conn, sqlScript);
                    script.Execute();
                }

                // 5. Сохраняем настройки в конфиг
                DbConfig.Server = txtServer.Text.Trim();
                DbConfig.Port = (int)nudPort.Value;
                DbConfig.Database = txtDatabase.Text.Trim();
                DbConfig.User = txtUser.Text.Trim();
                DbConfig.Password = txtPassword.Text;
                DbConfig.Save();

                // 6. Создаем пользователей по умолчанию (admin, manager, seller)
                try
                {
                    DbInitializer.EnsureDefaultUsers();
                }
                catch { }

                MessageHelper.ShowInfo("База данных и таблицы успешно созданы/восстановлены! Настройки сохранены.");
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка импорта SQL: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}