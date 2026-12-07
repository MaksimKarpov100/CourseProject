using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using BoardGame_Store.Helpers; // Для BackupHelper

namespace BoardGame_Store
{
    public partial class SpecialForm : Form
    {
        public SpecialForm()
        {
            InitializeComponent();
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, Color.FromArgb(220, 220, 220), ButtonBorderStyle.Solid);
            }
        }

        private void SpecialForm_Load(object sender, EventArgs e)
        {
            // Устанавливаем безопасную папку для бэкапов (Мои Документы)
            txtFolder.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BoardGameStore_Backups");
            if (!Directory.Exists(txtFolder.Text)) Directory.CreateDirectory(txtFolder.Text);
            RefreshBackupsList();
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbTables.Items.Count; i++) clbTables.SetItemChecked(i, true);
        }

        private void btnDeselectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbTables.Items.Count; i++) clbTables.SetItemChecked(i, false);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtFolder.Text = fbd.SelectedPath;
                RefreshBackupsList();
            }
        }

        // === ЭКСПОРТ В CSV (С КОДИРОВКОЙ ДЛЯ EXCEL) ===
        private void btnExportSelected_Click(object sender, EventArgs e)
        {
            if (clbTables.CheckedItems.Count == 0)
            {
                MessageHelper.ShowWarning("Отметьте хотя бы одну таблицу для экспорта!");
                return;
            }

            if (Directory.Exists(txtFolder.Text) == false) Directory.CreateDirectory(txtFolder.Text);

            int count = 0;
            Cursor = Cursors.WaitCursor;

            foreach (object item in clbTables.CheckedItems)
            {
                string tableName = item.ToString();
                try
                {
                    string sql = "SELECT * FROM `" + tableName + "`";
                    DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                    string filePath = Path.Combine(txtFolder.Text, tableName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
                    StringBuilder sb = new StringBuilder();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sb.Append(dt.Columns[i].ColumnName);
                        if (i < dt.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            sb.Append(row[i].ToString().Replace(";", ","));
                            if (i < dt.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    // UTF8Encoding(true) добавляет BOM, чтобы Excel корректно открыл кириллицу
                    File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
                    count++;
                    Log("Экспорт: " + tableName);
                }
                catch (Exception ex)
                {
                    Log("Ошибка экспорта " + tableName + ": " + ex.Message);
                }
            }

            Cursor = Cursors.Default;
            MessageHelper.ShowInfo("Успешно экспортировано таблиц: " + count);
        }

        // === РЕАЛЬНЫЙ ИМПОРТ ИЗ CSV ===
        private void btnImportCSV_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV файлы (*.csv)|*.csv";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() != DialogResult.OK) return;

            int imported = 0;
            int errors = 0;
            Cursor = Cursors.WaitCursor;

            // 1. Сортируем файлы в правильном порядке (чтобы не нарушать внешние ключи)
            string[] importOrder = { "statuses", "categories", "users", "customers", "board_games", "orders", "order_items" };

            string[] sortedFiles = (string[])ofd.FileNames.Clone();

            Array.Sort(sortedFiles, (f1, f2) =>
            {
                string t1 = GetTableNameFromFile(f1);
                string t2 = GetTableNameFromFile(f2);

                int index1 = Array.IndexOf(importOrder, t1);
                int index2 = Array.IndexOf(importOrder, t2);

                if (index1 == -1) index1 = 999;
                if (index2 == -1) index2 = 999;

                return index1.CompareTo(index2);
            });

            // 2. Импортируем в отсортированном порядке
            foreach (string filePath in sortedFiles)
            {
                try
                {
                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    string tableName = GetTableNameFromFile(filePath);

                    if (string.IsNullOrEmpty(tableName))
                    {
                        Log("Пропущен файл (неизвестная таблица): " + fileName);
                        continue;
                    }

                    string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                    if (lines.Length < 2) continue;

                    string[] headers = lines[0].Split(';');

                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] values = lines[i].Split(';');
                        if (values.Length != headers.Length) continue;

                        Dictionary<string, object> parameters = new Dictionary<string, object>();
                        string cols = "";
                        string paramStr = "";

                        for (int j = 0; j < headers.Length; j++)
                        {
                            string pName = "@p" + j;
                            string val = values[j].Trim();
                            object paramValue = val;

                            if (string.IsNullOrEmpty(val))
                            {
                                paramValue = DBNull.Value;
                            }
                            else if (val.Contains(" ") && val.Contains(":"))
                            {
                                string[] formats = { "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy HH:mm", "yyyy-MM-dd HH:mm:ss" };
                                if (DateTime.TryParseExact(val, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dt))
                                {
                                    paramValue = dt.ToString("yyyy-MM-dd HH:mm:ss");
                                }
                            }
                            else if (decimal.TryParse(val, out decimal dec))
                            {
                                paramValue = dec;
                            }

                            parameters.Add(pName, paramValue);
                            cols += "`" + headers[j] + "`";
                            paramStr += pName;

                            if (j < headers.Length - 1) { cols += ", "; paramStr += ", "; }
                        }

                        // REPLACE INTO перезаписывает, если запись уже есть
                        string sql = $"REPLACE INTO `{tableName}` ({cols}) VALUES ({paramStr})";
                        DatabaseHelper.ExecuteNonQuery(sql, parameters);
                        imported++;
                    }
                    Log("Импорт: " + fileName);
                }
                catch (Exception ex)
                {
                    errors++;
                    Log("Ошибка импорта " + Path.GetFileName(filePath) + ": " + ex.Message);
                }
            }

            Cursor = Cursors.Default;
            MessageHelper.ShowInfo($"Импорт завершен!\nДобавлено/обновлено строк: {imported}\nОшибок: {errors}");
        }

        // Вспомогательный метод для определения имени таблицы по имени файла
        private string GetTableNameFromFile(string filePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string[] knownTables = { "board_games", "order_items", "orders", "users", "statuses", "categories", "customers" };

            foreach (string table in knownTables)
            {
                if (fileName.StartsWith(table)) return table;
            }
            return null;
        }

        // === РУЧНОЙ БЭКАП ===
        private void btnBackupManual_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtFolder.Text)) Directory.CreateDirectory(txtFolder.Text);

            string fileName = "backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql";
            string filePath = Path.Combine(txtFolder.Text, fileName);
            Cursor = Cursors.WaitCursor;

            try
            {
                BackupHelper helper = new BackupHelper();
                if (helper.CreateBackup(filePath, out string error))
                {
                    Log("Бэкап создан: " + fileName);
                    MessageHelper.ShowInfo("Бэкап успешно создан!");
                    RefreshBackupsList();
                }
                else
                {
                    MessageHelper.ShowError("Ошибка: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // === ВОССТАНОВЛЕНИЕ БД (С ЗАЩИТОЙ ОТ GTID) ===
        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvBackups.CurrentRow == null)
            {
                MessageHelper.ShowWarning("Выберите файл резервной копии!");
                return;
            }

            string fileName = dgvBackups.CurrentRow.Cells[0].Value.ToString();
            string filePath = Path.Combine(txtFolder.Text, fileName);

            if (MessageHelper.AskConfirm("Восстановить базу данных из этого файла?") == false) return;

            Cursor = Cursors.WaitCursor;

            try
            {
                BackupHelper helper = new BackupHelper();
                if (helper.RestoreDatabase(filePath, out string error))
                {
                    Log("Восстановлено из " + fileName);
                    MessageHelper.ShowInfo("База данных успешно восстановлена!");
                }
                else
                {
                    MessageHelper.ShowError("Ошибка восстановления: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // === ОТЧЕТ В EXCEL ===
        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Студент Курсового");
            try
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@df", dtpFrom.Value.Date);
                parameters.Add("@dt", dtpTo.Value.Date.AddDays(1));

                string sql = "SELECT o.order_id, c.full_name, o.order_date, o.total_amount FROM orders o JOIN customers c ON o.customer_id = c.customer_id WHERE o.order_date >= @df AND o.order_date < @dt ORDER BY o.order_date ASC";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count == 0)
                {
                    MessageHelper.ShowWarning("Нет данных за выбранный период.");
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel документ (*.xlsx)|*.xlsx";
                sfd.FileName = "Отчет_о_продажах_" + dtpFrom.Value.ToString("ddMMyyyy") + ".xlsx";
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Отчет");

                    worksheet.Column(1).Width = 12;
                    worksheet.Column(2).Width = 35;
                    worksheet.Column(3).Width = 25;
                    worksheet.Column(4).Width = 15;

                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "МАГАЗИН НАСТОЛЬНЫХ ИГР";
                    worksheet.Cells["A1"].Style.Font.Name = "Arial";
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A2:D2"].Merge = true;
                    worksheet.Cells["A2"].Value = "Отчет о продажах";
                    worksheet.Cells["A2"].Style.Font.Name = "Arial";
                    worksheet.Cells["A2"].Style.Font.Size = 18;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Color.SetColor(System.Drawing.Color.DarkSlateGray);
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells["A4:D4"].Merge = true;
                    worksheet.Cells["A4"].Value = "Период: с " + dtpFrom.Value.ToShortDateString() + " по " + dtpTo.Value.ToShortDateString();
                    worksheet.Cells["A4"].Style.Font.Name = "Arial";
                    worksheet.Cells["A4"].Style.Font.Size = 12;
                    worksheet.Cells["A4"].Style.Font.Italic = true;
                    worksheet.Cells["A4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    worksheet.Cells["A6"].Value = "№ Заказа";
                    worksheet.Cells["B6"].Value = "Клиент";
                    worksheet.Cells["C6"].Value = "Дата оформления";
                    worksheet.Cells["D6"].Value = "Сумма (руб.)";

                    using (ExcelRange headerRange = worksheet.Cells["A6:D6"])
                    {
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Font.Name = "Arial";
                        headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.DarkSlateGray);
                        headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        headerRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
                    }
                    worksheet.Row(6).Height = 25;

                    int row = 7;
                    decimal totalSum = 0;

                    foreach (DataRow r in dt.Rows)
                    {
                        worksheet.Cells[row, 1].Value = r["order_id"].ToString();
                        worksheet.Cells[row, 2].Value = r["full_name"].ToString();
                        worksheet.Cells[row, 3].Value = Convert.ToDateTime(r["order_date"]).ToString("dd.MM.yyyy HH:mm");
                        worksheet.Cells[row, 4].Value = Convert.ToDecimal(r["total_amount"]);

                        totalSum += Convert.ToDecimal(r["total_amount"]);

                        using (ExcelRange rowRange = worksheet.Cells[row, 1, row, 4])
                        {
                            rowRange.Style.Font.Name = "Arial";
                            rowRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            rowRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rowRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rowRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        }

                        worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        worksheet.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        worksheet.Cells[row, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                        if (row % 2 == 0)
                        {
                            worksheet.Cells[row, 1, row, 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[row, 1, row, 4].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.WhiteSmoke);
                        }
                        row++;
                    }

                    worksheet.Cells[row, 3].Value = "ИТОГО:";
                    worksheet.Cells[row, 4].Value = totalSum.ToString("0.00");

                    using (ExcelRange totalRange = worksheet.Cells[row, 1, row, 4])
                    {
                        totalRange.Style.Font.Bold = true;
                        totalRange.Style.Font.Name = "Arial";
                        totalRange.Style.Border.Top.Style = ExcelBorderStyle.Medium;
                        totalRange.Style.Border.Bottom.Style = ExcelBorderStyle.Double;
                    }
                    worksheet.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    int footerRow = row + 3;

                    worksheet.Cells[footerRow, 1].Value = "Отчет сформирован: " + CurrentUser.FullName;
                    worksheet.Cells[footerRow, 1].Style.Font.Italic = true;
                    worksheet.Cells[footerRow, 1].Style.Font.Size = 10;

                    worksheet.Cells[footerRow + 1, 1].Value = "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                    worksheet.Cells[footerRow + 1, 1].Style.Font.Italic = true;
                    worksheet.Cells[footerRow + 1, 1].Style.Font.Size = 10;

                    worksheet.Cells[footerRow, 3].Value = "____________________";
                    worksheet.Cells[footerRow, 3, footerRow, 4].Merge = true;
                    worksheet.Cells[footerRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells[footerRow + 1, 3].Value = "(подпись директора)";
                    worksheet.Cells[footerRow + 1, 3, footerRow + 1, 4].Merge = true;
                    worksheet.Cells[footerRow + 1, 3].Style.Font.Size = 9;
                    worksheet.Cells[footerRow + 1, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[footerRow + 1, 3].Style.Font.Color.SetColor(System.Drawing.Color.Gray);

                    worksheet.PrinterSettings.FitToPage = true;
                    worksheet.PrinterSettings.Orientation = eOrientation.Portrait;

                    FileInfo fileInfo = new FileInfo(sfd.FileName);
                    package.SaveAs(fileInfo);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    MessageHelper.ShowInfo("Отчет успешно сформирован!");
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка формирования отчета: " + ex.Message);
            }
        }

        // === СПИСОК БЭКАПОВ И ЛОГИ ===
        private void RefreshBackupsList()
        {
            string folder = txtFolder.Text;
            if (Directory.Exists(folder) == false)
            {
                dgvBackups.DataSource = null;
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("Имя файла");
            dt.Columns.Add("Дата");
            dt.Columns.Add("Размер");

            string[] files = Directory.GetFiles(folder, "*.sql");
            Array.Sort(files);
            Array.Reverse(files);

            foreach (string file in files)
            {
                FileInfo fi = new FileInfo(file);
                dt.Rows.Add(fi.Name, fi.CreationTime.ToString("dd.MM.yyyy HH:mm"), (fi.Length / 1024) + " КБ");
            }

            dgvBackups.DataSource = dt;
        }

        private void Log(string message)
        {
            string logLine = DateTime.Now.ToString("HH:mm:ss") + " - " + message + Environment.NewLine;
            txtLog.AppendText(logLine);
        }
    }
}