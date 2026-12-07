using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions; // Добавили для восстановления
using System.Windows.Forms;
using MySql.Data.MySqlClient; // Добавили для подключения к БД

namespace BoardGame_Store.Helpers
{
    public class BackupHelper
    {
        private readonly string _configPath;

        public BackupHelper()
        {
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "BoardGameStore");

            Directory.CreateDirectory(appFolder);
            _configPath = Path.Combine(appFolder, "mysqldump_path.txt");
        }

        // Метод создания бэкапа через утилиту mysqldump
        public bool CreateBackup(string outputFilePath, out string error)
        {
            error = string.Empty;
            string mysqldump = FindMysqldumpPath();

            if (string.IsNullOrEmpty(mysqldump))
            {
                error = "mysqldump.exe не найден! Убедитесь, что MySQL установлен.";
                return false;
            }

            // ИСПРАВЛЕНИЕ: Добавлен --set-gtid-purged=OFF, чтобы не было ошибок при восстановлении
            string args = "--set-gtid-purged=OFF --host=" + DbConfig.Server + " --port=" + DbConfig.Port + " -u" + DbConfig.User + " ";

            if (!string.IsNullOrEmpty(DbConfig.Password))
            {
                args += "-p" + DbConfig.Password + " ";
            }

            args += "--databases " + DbConfig.Database + " --result-file=\"" + outputFilePath + "\"";

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = mysqldump;
            psi.Arguments = args;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardError = true;

            using (Process process = Process.Start(psi))
            {
                string err = process.StandardError.ReadToEnd(); // Читаем ошибки
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    return true;
                }

                error = err;
                return false;
            }
        }

        // НОВЫЙ МЕТОД: Восстановление БД из SQL-файла
        public bool RestoreDatabase(string filePath, out string error)
        {
            error = string.Empty;
            try
            {
                // 1. Подключаемся к серверу БЕЗ указания базы (чтобы создать её, если нет)
                string serverConn = "server=" + DbConfig.Server + ";port=" + DbConfig.Port + ";user=" + DbConfig.User + ";password=" + DbConfig.Password + ";charset=utf8mb4;AllowPublicKeyRetrieval=True;";

                using (MySqlConnection conn = new MySqlConnection(serverConn))
                {
                    conn.Open();

                    // Создаем БД, если её нет
                    MySqlCommand cmdCreate = new MySqlCommand("CREATE DATABASE IF NOT EXISTS `" + DbConfig.Database + "`", conn);
                    cmdCreate.ExecuteNonQuery();

                    // Переключаемся на неё
                    conn.ChangeDatabase(DbConfig.Database);

                    // 2. Читаем файл
                    string sqlScript = File.ReadAllText(filePath);

                    // 3. ИСПРАВЛЕНИЕ ОШИБКИ: Удаляем строки с GTID_PURGED, которые ломают восстановление
                    sqlScript = Regex.Replace(sqlScript, @"SET\s+@@GLOBAL\.GTID_PURGED.*?;", "", RegexOptions.IgnoreCase);

                    // 4. Выполняем скрипт
                    MySqlScript script = new MySqlScript(conn, sqlScript);
                    script.Execute();
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Твой метод поиска (без изменений)
        public string FindMysqldumpPath()
        {
            if (File.Exists(_configPath))
            {
                string savedPath = File.ReadAllText(_configPath).Trim();
                if (File.Exists(savedPath))
                {
                    return savedPath;
                }
            }

            string foundPath = SearchOnDriveC(@"C:\");
            if (!string.IsNullOrEmpty(foundPath))
            {
                File.WriteAllText(_configPath, foundPath);
                return foundPath;
            }

            return AskUserForFile();
        }

        // Твой рекурсивный поиск (без изменений)
        private string SearchOnDriveC(string folder)
        {
            if (!Directory.Exists(folder) || folder.Equals(@"C:\Windows", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            try
            {
                string[] files = Directory.GetFiles(folder, "mysqldump.exe");
                if (files.Length > 0)
                {
                    return files[0];
                }

                foreach (string subDir in Directory.GetDirectories(folder))
                {
                    string result = SearchOnDriveC(subDir);
                    if (result != null)
                    {
                        return result;
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        // Твой диалог выбора файла (без изменений)
        private string AskUserForFile()
        {
            DialogResult result = MessageBox.Show(
                "Программа не смогла автоматически найти утилиту 'mysqldump.exe' на диске C:\\.\n\n" +
                "Нажмите ОК, чтобы указать путь к ней вручную.",
                "Поиск mysqldump.exe",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.OK)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "mysqldump.exe|mysqldump.exe";
                    ofd.Title = "Выберите файл mysqldump.exe";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(_configPath, ofd.FileName);
                        return ofd.FileName;
                    }
                }
            }

            return null;
        }
    }
}