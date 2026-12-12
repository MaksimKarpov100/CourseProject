using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BoardGame_Store
{
    public partial class GamesForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private int totalPages = 1;
        private int selectedGameId = 0;
        private bool isLoaded = false;

        public GamesForm()
        {
            InitializeComponent();
            ApplyRolePermissions();
            SetupFilters();

            // Растягиваем карточки при изменении размера окна
            flpCatalog.SizeChanged += (s, ev) => {
                foreach (Control c in flpCatalog.Controls)
                {
                    c.Width = flpCatalog.Width - 25;
                }
            };
        }

        public GamesForm(bool isManagerMode) : this() { }

        public void RefreshData() { LoadGames(); }

        private void SetupFilters()
        {
            cmbPageSize.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            LoadCategoriesForFilters();
        }

        private void ApplyRolePermissions()
        {
            // Продавцу запрещаем редактировать и списывать
            if (CurrentUser.Role == "Продавец")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnWriteOff.Visible = false;
            }
        }

        private void GamesForm_Load(object sender, EventArgs e)
        {
            isLoaded = true;
            LoadGames();
        }

        private void LoadCategoriesForFilters()
        {
            try
            {
                string sql = "SELECT category_id, category_name FROM categories ORDER BY category_name";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                DataRow row = dt.NewRow();
                row["category_id"] = 0;
                row["category_name"] = "Все категории";
                dt.Rows.InsertAt(row, 0);

                cmbCategory.DataSource = dt;
                cmbCategory.DisplayMember = "category_name";
                cmbCategory.ValueMember = "category_id";
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка загрузки категорий: " + ex.Message); }
        }

        private void LoadGames()
        {
            if (isLoaded == false) return;

            try
            {
                string whereClause = " WHERE 1=1 ";
                Dictionary<string, object> parameters = new Dictionary<string, object>();

                if (string.IsNullOrWhiteSpace(txtSearch.Text) == false && txtSearch.Text != "Поиск...")
                {
                    whereClause += " AND g.title LIKE @search ";
                    parameters.Add("@search", "%" + txtSearch.Text + "%");
                }

                if (cmbCategory.SelectedIndex > 0)
                {
                    whereClause += " AND g.category_id = @cat ";
                    parameters.Add("@cat", cmbCategory.SelectedValue);
                }

                string sqlCount = "SELECT COUNT(*) FROM board_games g " + whereClause;
                totalRecords = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sqlCount, parameters));

                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages < 1) totalPages = 1;
                if (currentPage > totalPages) currentPage = totalPages;

                string orderBy = " ORDER BY g.title ASC ";
                if (cmbSort.SelectedIndex == 1) orderBy = " ORDER BY g.price ASC ";
                else if (cmbSort.SelectedIndex == 2) orderBy = " ORDER BY g.stock_quantity ASC ";

                string sqlData = "SELECT g.game_id, g.title, g.description, g.price, g.stock_quantity, g.image_data " +
                                 "FROM board_games g " + whereClause + orderBy + " LIMIT @offset, @pageSize";

                parameters.Add("@offset", (currentPage - 1) * pageSize);
                parameters.Add("@pageSize", pageSize);

                DataTable dt = DatabaseHelper.ExecuteQuery(sqlData, parameters);

                flpCatalog.Controls.Clear();
                selectedGameId = 0;

                Image defaultImage = Properties.Resources.picture;

                foreach (DataRow row in dt.Rows)
                {
                    int gameId = Convert.ToInt32(row["game_id"]);
                    string title = row["title"].ToString();
                    string desc = row["description"].ToString();
                    decimal price = Convert.ToDecimal(row["price"]);
                    int stock = Convert.ToInt32(row["stock_quantity"]);

                    int discount = 0;
                    if (stock > 1000) discount = 20;
                    else if (stock > 500) discount = 15;
                    else if (stock > 200) discount = 10;

                    Image gameImage = defaultImage;
                    if (row["image_data"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])row["image_data"];
                        if (imgBytes.Length > 0)
                        {
                            try { using (MemoryStream ms = new MemoryStream(imgBytes)) { gameImage = Image.FromStream(ms); } }
                            catch { gameImage = defaultImage; }
                        }
                    }

                    Panel card = new Panel();
                    card.Width = flpCatalog.Width - 25;
                    card.Height = 140;
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Margin = new Padding(5);
                    card.Cursor = Cursors.Hand;
                    card.Tag = gameId;

                    TableLayoutPanel tlp = new TableLayoutPanel();
                    tlp.Dock = DockStyle.Fill;
                    tlp.ColumnCount = 3;
                    tlp.RowCount = 1;
                    tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
                    tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                    tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
                    tlp.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
                    card.Controls.Add(tlp);

                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Image = gameImage;
                    pb.Margin = new Padding(5);
                    tlp.Controls.Add(pb, 0, 0);

                    Panel pnlInfo = new Panel();
                    pnlInfo.Dock = DockStyle.Fill;
                    pnlInfo.Padding = new Padding(10, 5, 10, 5);

                    Label lblTitle = new Label() { Text = title, Font = new Font("Tahoma", 12, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
                    Label lblDesc = new Label() { Text = desc, Font = new Font("Tahoma", 10), Dock = DockStyle.Fill };
                    Label lblPrice = new Label() { Text = $"Цена: {price} руб.", Font = new Font("Tahoma", 11, FontStyle.Bold), ForeColor = Color.DarkBlue, Dock = DockStyle.Bottom, Height = 25 };

                    pnlInfo.Controls.Add(lblDesc);
                    pnlInfo.Controls.Add(lblPrice);
                    pnlInfo.Controls.Add(lblTitle);
                    tlp.Controls.Add(pnlInfo, 1, 0);

                    Panel pnlDiscount = new Panel();
                    pnlDiscount.Dock = DockStyle.Fill;
                    pnlDiscount.Padding = new Padding(5);

                    Label lblDiscTitle = new Label() { Text = "Размер скидки", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 35, Font = new Font("Tahoma", 10, FontStyle.Bold) };
                    Label lblDiscValue = new Label() { Text = discount > 0 ? $"{discount}%" : "Нет", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, Font = new Font("Tahoma", 20, FontStyle.Bold), ForeColor = discount > 0 ? Color.Red : Color.Gray };

                    pnlDiscount.Controls.Add(lblDiscValue);
                    pnlDiscount.Controls.Add(lblDiscTitle);
                    tlp.Controls.Add(pnlDiscount, 2, 0);

                    flpCatalog.Controls.Add(card);

                    // ВАЖНО: Подписываем все вложенные элементы на событие клика
                    AddClickEvent(card, card);
                }

                lblCount.Text = "Количество записей: " + totalRecords;
                lblPageInfo.Text = "Страница " + currentPage + " из " + totalPages;
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка: " + ex.Message); }
        }

        // Рекурсивно добавляет событие клика на все дочерние элементы
        private void AddClickEvent(Control parent, Panel card)
        {
            parent.Click += (s, ev) => SelectCard(card);
            foreach (Control child in parent.Controls)
            {
                AddClickEvent(child, card);
            }
        }

        // Обработка выбора карточки (подсветка)
        private void SelectCard(Panel card)
        {
            // Сбрасываем цвет у всех карточек
            foreach (Control c in flpCatalog.Controls)
            {
                if (c is Panel pnl) SetColorRecursive(pnl, Color.White);
            }

            // Подсвечиваем выбранную
            SetColorRecursive(card, Color.LightCyan);
            selectedGameId = (int)card.Tag;
        }

        // Меняем цвет фона у панелей (чтобы не закрашивать картинки и текст)
        private void SetColorRecursive(Control ctrl, Color color)
        {
            if (ctrl is Panel || ctrl is TableLayoutPanel)
            {
                ctrl.BackColor = color;
            }
            foreach (Control child in ctrl.Controls)
            {
                SetColorRecursive(child, color);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { if (isLoaded) { currentPage = 1; LoadGames(); } }
        private void txtSearch_Enter(object sender, EventArgs e) { if (txtSearch.Text == "Поиск...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.Black; } }
        private void txtSearch_Leave(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Поиск..."; txtSearch.ForeColor = Color.Gray; } }
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) { if (isLoaded) { currentPage = 1; LoadGames(); } }
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) { if (isLoaded) LoadGames(); }
        private void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e) { if (isLoaded && cmbPageSize.SelectedItem != null) { pageSize = int.Parse(cmbPageSize.SelectedItem.ToString()); currentPage = 1; LoadGames(); } }
        private void btnFirst_Click(object sender, EventArgs e) { currentPage = 1; LoadGames(); }
        private void btnPrev_Click(object sender, EventArgs e) { if (currentPage > 1) currentPage--; LoadGames(); }
        private void btnNext_Click(object sender, EventArgs e) { if (currentPage < totalPages) currentPage++; LoadGames(); }
        private void btnLast_Click(object sender, EventArgs e) { currentPage = totalPages; LoadGames(); }

        private void btnAdd_Click(object sender, EventArgs e) { GameEditForm form = new GameEditForm(); form.ShowDialog(); LoadGames(); }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedGameId == 0) { MessageHelper.ShowWarning("Выберите товар (клик по карточке)!"); return; }
            GameEditForm form = new GameEditForm(selectedGameId); form.ShowDialog(); LoadGames();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGameId == 0) { MessageHelper.ShowWarning("Выберите товар (клик по карточке)!"); return; }
            if (MessageHelper.AskConfirm("Удалить выбранный товар?") == true)
            {
                try
                {
                    Dictionary<string, object> pItems = new Dictionary<string, object>();
                    pItems.Add("@id", selectedGameId);
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM order_items WHERE game_id = @id", pItems);
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM board_games WHERE game_id = @id", pItems);
                    MessageHelper.ShowInfo("Товар удален!");
                    LoadGames();
                }
                catch (Exception ex) { MessageHelper.ShowError("Ошибка: " + ex.Message); }
            }
        }

        // Кнопка открытия формы списания
        private void btnWriteOff_Click(object sender, EventArgs e)
        {
            WriteOffForm form = new WriteOffForm();
            form.ShowDialog();

            // Обновляем список после закрытия формы (остатки изменились)
            LoadGames();
        }
    }
}