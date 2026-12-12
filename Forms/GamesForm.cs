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
        }

        public GamesForm(bool isManagerMode)
        {
            InitializeComponent();
            ApplyRolePermissions();
            SetupFilters();
        }

        public void RefreshData()
        {
            LoadGames();
        }

        private void SetupFilters()
        {
            cmbPageSize.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            LoadCategoriesForFilters();
        }

        private void ApplyRolePermissions()
        {
            if (CurrentUser.Role == "Продавец")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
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
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки категорий: " + ex.Message);
            }
        }

        // ГЛАВНЫЙ МЕТОД: Загрузка карточек по макету
        private void LoadGames()
        {
            if (isLoaded == false) return;

            try
            {
                string whereClause = " WHERE 1=1 ";
                Dictionary<string, object> parameters = new Dictionary<string, object>();

                if (string.IsNullOrWhiteSpace(txtSearch.Text) == false && txtSearch.Text != "Поиск...")
                {
                    whereClause = whereClause + " AND g.title LIKE @search ";
                    parameters.Add("@search", "%" + txtSearch.Text + "%");
                }

                if (cmbCategory.SelectedIndex > 0)
                {
                    whereClause = whereClause + " AND g.category_id = @cat ";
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

                // ВАЖНО: Добавлен g.description для макета
                string sqlData = "SELECT g.game_id, g.title, g.description, g.price, g.stock_quantity, g.image_data " +
                                 "FROM board_games g " + whereClause + orderBy + " LIMIT @offset, @pageSize";

                parameters.Add("@offset", (currentPage - 1) * pageSize);
                parameters.Add("@pageSize", pageSize);

                DataTable dt = DatabaseHelper.ExecuteQuery(sqlData, parameters);

                flpCatalog.Controls.Clear(); // Очищаем старые карточки
                selectedGameId = 0;

                Image defaultImage = Properties.Resources.picture;

                foreach (DataRow row in dt.Rows)
                {
                    int gameId = Convert.ToInt32(row["game_id"]);
                    string title = row["title"].ToString();
                    string desc = row["description"].ToString();
                    decimal price = Convert.ToDecimal(row["price"]);
                    int stock = Convert.ToInt32(row["stock_quantity"]);

                    // ЛОГИКА СКИДКИ (Задание 05)
                    int discount = 0;
                    if (stock > 1000) discount = 20;
                    else if (stock > 500) discount = 15;
                    else if (stock > 200) discount = 10;

                    // Грузим картинку
                    Image gameImage = defaultImage;
                    if (row["image_data"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])row["image_data"];
                        if (imgBytes.Length > 0)
                        {
                            try
                            {
                                using (MemoryStream ms = new MemoryStream(imgBytes))
                                {
                                    gameImage = Image.FromStream(ms);
                                }
                            }
                            catch { gameImage = defaultImage; }
                        }
                    }

                    // --- СОЗДАНИЕ КАРТОЧКИ (как на макете) ---
                    Panel card = new Panel();
                    card.Size = new Size(930, 140);
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Margin = new Padding(5);
                    card.Cursor = Cursors.Hand;
                    card.Tag = gameId;
                    card.Click += (s, ev) => SelectCard(card);

                    // 1. КОЛОНКА: ФОТО
                    Panel pnlPhoto = new Panel();
                    pnlPhoto.Size = new Size(150, 120);
                    pnlPhoto.Location = new Point(10, 10);
                    pnlPhoto.BorderStyle = BorderStyle.FixedSingle;
                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Image = gameImage;
                    pnlPhoto.Controls.Add(pb);
                    card.Controls.Add(pnlPhoto);

                    // 2. КОЛОНКА: ИНФОРМАЦИЯ
                    Panel pnlInfo = new Panel();
                    pnlInfo.Size = new Size(550, 120);
                    pnlInfo.Location = new Point(170, 10);
                    pnlInfo.BorderStyle = BorderStyle.FixedSingle;

                    Label lblTitle = new Label() { Text = title, Font = new Font("Tahoma", 12, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
                    Label lblDesc = new Label() { Text = desc, Font = new Font("Tahoma", 10), AutoSize = true, Location = new Point(10, 40), MaximumSize = new Size(530, 0) };
                    Label lblPrice = new Label() { Text = $"Цена: {price} руб.", Font = new Font("Tahoma", 11, FontStyle.Bold), AutoSize = true, Location = new Point(10, 90), ForeColor = Color.DarkBlue };

                    pnlInfo.Controls.Add(lblTitle);
                    pnlInfo.Controls.Add(lblDesc);
                    pnlInfo.Controls.Add(lblPrice);
                    card.Controls.Add(pnlInfo);

                    // 3. КОЛОНКА: СКИДКА
                    Panel pnlDiscount = new Panel();
                    pnlDiscount.Size = new Size(180, 120);
                    pnlDiscount.Location = new Point(730, 10);
                    pnlDiscount.BorderStyle = BorderStyle.FixedSingle;

                    Label lblDiscTitle = new Label() { Text = "Размер\nскидки", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 40, Font = new Font("Tahoma", 10, FontStyle.Bold) };
                    Label lblDiscValue = new Label()
                    {
                        Text = discount > 0 ? $"{discount}%" : "Нет",
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill,
                        Font = new Font("Tahoma", 18, FontStyle.Bold),
                        ForeColor = discount > 0 ? Color.Red : Color.Gray
                    };

                    pnlDiscount.Controls.Add(lblDiscValue);
                    pnlDiscount.Controls.Add(lblDiscTitle);
                    card.Controls.Add(pnlDiscount);

                    flpCatalog.Controls.Add(card);
                }

                lblCount.Text = "Количество записей: " + totalRecords;
                lblPageInfo.Text = "Страница " + currentPage + " из " + totalPages;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки данных: " + ex.Message);
            }
        }

        // Клик по карточке выделяет её
        private void SelectCard(Panel card)
        {
            foreach (Control c in flpCatalog.Controls)
            {
                c.BackColor = Color.White;
            }
            card.BackColor = Color.LightCyan;
            selectedGameId = (int)card.Tag;
        }

        // Обработчики фильтров и пагинации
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

        // CRUD операции (остались прежними)
        private void btnAdd_Click(object sender, EventArgs e) { GameEditForm form = new GameEditForm(); form.ShowDialog(); LoadGames(); }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedGameId == 0) { MessageHelper.ShowWarning("Выберите товар (кликните по карточке)!"); return; }
            GameEditForm form = new GameEditForm(selectedGameId); form.ShowDialog(); LoadGames();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedGameId == 0) { MessageHelper.ShowWarning("Выберите товар (кликните по карточке)!"); return; }

            if (MessageHelper.AskConfirm("Удалить выбранный товар?") == true)
            {
                try
                {
                    Dictionary<string, object> pItems = new Dictionary<string, object>();
                    pItems.Add("@id", selectedGameId);
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM order_items WHERE game_id = @id", pItems);

                    Dictionary<string, object> pGame = new Dictionary<string, object>();
                    pGame.Add("@id", selectedGameId);
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM board_games WHERE game_id = @id", pGame);

                    MessageHelper.ShowInfo("Товар удален!");
                    LoadGames();
                }
                catch (Exception ex) { MessageHelper.ShowError("Ошибка: " + ex.Message); }
            }
        }
    }
}