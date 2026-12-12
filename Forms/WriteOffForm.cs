using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BoardGame_Store
{
    public partial class WriteOffForm : Form
    {
        private int selectedGameId = 0;
        private string selectedGameTitle = "";
        private decimal selectedPrice = 0;

        public WriteOffForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем только те товары, которые есть в наличии (больше 0)
            string sql = "SELECT game_id, title, price, stock_quantity FROM board_games WHERE stock_quantity > 0";
            dgv.DataSource = DatabaseHelper.ExecuteQuery(sql);

            if (dgv.Columns.Contains("game_id")) dgv.Columns["game_id"].Visible = false;
            if (dgv.Columns.Contains("title")) dgv.Columns["title"].HeaderText = "Наименование";
            if (dgv.Columns.Contains("price")) dgv.Columns["price"].HeaderText = "Цена";
            if (dgv.Columns.Contains("stock_quantity")) dgv.Columns["stock_quantity"].HeaderText = "Остаток";
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null && dgv.CurrentRow.Cells["stock_quantity"].Value != null)
            {
                selectedGameId = Convert.ToInt32(dgv.CurrentRow.Cells["game_id"].Value);
                selectedGameTitle = dgv.CurrentRow.Cells["title"].Value.ToString();
                selectedPrice = Convert.ToDecimal(dgv.CurrentRow.Cells["price"].Value);

                // Устанавливаем максимально возможное значение для списания
                int stock = Convert.ToInt32(dgv.CurrentRow.Cells["stock_quantity"].Value);
                nudQty.Maximum = stock > 0 ? stock : 1;

                // Сбрасываем текущее значение до 1
                if (nudQty.Value > nudQty.Maximum)
                    nudQty.Value = nudQty.Maximum;
            }
        }

        // ЗАЩИТА: Если пользователь вводит число с клавиатуры больше максимума, принудительно ставим максимум
        private void nudQty_ValueChanged(object sender, EventArgs e)
        {
            if (nudQty.Value > nudQty.Maximum)
            {
                nudQty.Value = nudQty.Maximum;
            }
            else if (nudQty.Value < nudQty.Minimum)
            {
                nudQty.Value = nudQty.Minimum;
            }
        }

        private void BtnWriteOff_Click(object sender, EventArgs e)
        {
            if (selectedGameId == 0) { MessageBox.Show("Выберите товар для списания!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int qty = (int)nudQty.Value;
            string reason = cmbReason.SelectedItem != null ? cmbReason.SelectedItem.ToString() : "Не указана";
            decimal totalSum = qty * selectedPrice;

            // Дополнительная проверка перед отправкой в БД
            if (qty > nudQty.Maximum)
            {
                MessageBox.Show("Вы не можете списать больше, чем есть на складе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 1. Обновляем остатки в БД
                var p1 = new Dictionary<string, object> { { "@qty", qty }, { "@id", selectedGameId } };
                DatabaseHelper.ExecuteNonQuery("UPDATE board_games SET stock_quantity = stock_quantity - @qty WHERE game_id = @id", p1);

                // 2. Заносим в историю списаний
                var p2 = new Dictionary<string, object> {
                    { "@uid", CurrentUser.UserId },
                    { "@gid", selectedGameId },
                    { "@qty", qty },
                    { "@reason", reason },
                    { "@sum", totalSum }
                };
                DatabaseHelper.ExecuteNonQuery("INSERT INTO write_offs (user_id, game_id, quantity, reason, total_sum) VALUES (@uid, @gid, @qty, @reason, @sum)", p2);

                MessageBox.Show("Товар успешно списан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData(); // Обновляем таблицу
                PrintAct(qty, reason, totalSum); // Открываем окно печати
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при списании: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintAct(int qty, string reason, decimal totalSum)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                Font fN = new Font("Arial", 12);
                Font fB = new Font("Arial", 12, FontStyle.Bold);
                Font fT = new Font("Arial", 16, FontStyle.Bold);

                ev.Graphics.DrawString("АКТ О СПИСАНИИ ТОВАРОВ", fT, Brushes.Black, 180, 50);

                ev.Graphics.DrawString($"Дата составления: {DateTime.Now.ToShortDateString()}", fN, Brushes.Black, 50, 100);
                ev.Graphics.DrawString($"Оформил (Сотрудник): {CurrentUser.FullName}", fN, Brushes.Black, 50, 130);

                ev.Graphics.DrawString("Наименование товара:", fB, Brushes.Black, 50, 180);
                ev.Graphics.DrawString(selectedGameTitle, fN, Brushes.Black, 250, 180);

                ev.Graphics.DrawString("Количество:", fB, Brushes.Black, 50, 210);
                ev.Graphics.DrawString($"{qty} шт.", fN, Brushes.Black, 250, 210);

                ev.Graphics.DrawString("Причина списания:", fB, Brushes.Black, 50, 240);
                ev.Graphics.DrawString(reason, fN, Brushes.Black, 250, 240);

                ev.Graphics.DrawString("Общая сумма:", fB, Brushes.Black, 50, 270);
                ev.Graphics.DrawString($"{totalSum} руб.", fN, Brushes.Black, 250, 270);

                ev.Graphics.DrawString("Подпись сотрудника: ___________________", fN, Brushes.Black, 50, 350);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }
    }
}