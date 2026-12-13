using System;
using System.Windows.Forms;

namespace BoardGame_Store
{
    public partial class MainFormManager : Form
    {
        private OrdersListForm ordersForm;
        private GamesForm gamesForm;
        private CatalogsForm catalogsForm;

        public MainFormManager()
        {
            InitializeComponent();
            lblUserInfo.Text = CurrentUser.FullName + " (" + CurrentUser.Role + ")";

            // Скрываем вкладки без прав
            if (!CurrentUser.HasPermission("Games", "view")) tabMain.TabPages.Remove(tabGames);
            if (!CurrentUser.HasPermission("Orders", "view")) tabMain.TabPages.Remove(tabOrders);
            if (!CurrentUser.HasPermission("Catalogs", "view")) tabMain.TabPages.Remove(tabCatalogs);
        }

        private void MainFormManager_Load(object sender, EventArgs e)
        {
            // Безопасный выбор вкладки по умолчанию
            if (tabMain.TabPages.Contains(tabGames)) tabMain.SelectedTab = tabGames;
            else if (tabMain.TabPages.Count > 0) tabMain.SelectedTab = tabMain.TabPages[0];

            if (tabMain.SelectedTab == tabGames && (gamesForm == null || gamesForm.IsDisposed))
            {
                gamesForm = new GamesForm(true);
                LoadFormInTab(gamesForm, tabGames);
            }
        }

        private void LoadFormInTab(Form form, TabPage page)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            page.Controls.Add(form);
            form.Show();

            foreach (Control c in form.Controls)
            {
                if (c.Name == "btnBack")
                {
                    c.Visible = false;
                }
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabMain.SelectedTab == tabGames)
                {
                    if (gamesForm == null || gamesForm.IsDisposed)
                    {
                        gamesForm = new GamesForm(true);
                        LoadFormInTab(gamesForm, tabGames);
                    }
                    else gamesForm.RefreshData();
                }
                else if (tabMain.SelectedTab == tabOrders)
                {
                    if (ordersForm == null || ordersForm.IsDisposed)
                    {
                        ordersForm = new OrdersListForm();
                        LoadFormInTab(ordersForm, tabOrders);
                    }
                    else ordersForm.RefreshData();
                }
                else if (tabMain.SelectedTab == tabCatalogs)
                {
                    if (catalogsForm == null || catalogsForm.IsDisposed)
                    {
                        catalogsForm = new CatalogsForm(0);
                        LoadFormInTab(catalogsForm, tabCatalogs);
                    }
                    else catalogsForm.RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка при переключении вкладки: " + ex.Message);
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageHelper.AskConfirm("Вы уверены, что хотите выйти из программы?") == true)
            {
                Application.Exit(); 
            }
        }
    }
}