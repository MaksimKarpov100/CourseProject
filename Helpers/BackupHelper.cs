using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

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

        public bool CreateBackup(string outputFilePath, out string error)
        {
            error = string.Empty;
            string mysqldump = FindMysqldumpPath();

            if (string.IsNullOrEmpty(mysqldump))
            {
                error = "mysqldump.exe не найден! Убедитесь, что MySQL установлен.";
                return false;
            }

            string args = "--host=" + DbConfig.Server + " --port=" + DbConfig.Port + " -u" + DbConfig.User + " ";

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
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    return true;
                }

                error = process.StandardError.ReadToEnd();
                return false;
            }
        }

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
