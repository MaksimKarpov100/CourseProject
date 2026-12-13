using System;
using System.Windows.Forms;

namespace BoardGame_Store
{
    public partial class MainFormSeller : Form
    {
        private OrdersListForm ordersForm;
        private GamesForm gamesForm;
        private CatalogsForm catalogsForm;

        public MainFormSeller()
        {
            InitializeComponent();
            lblUserInfo.Text = CurrentUser.FullName + " (" + CurrentUser.Role + ")";

            // Скрываем вкладки без прав
            if (!CurrentUser.HasPermission("Orders", "view")) tabMain.TabPages.Remove(tabOrders);
            if (!CurrentUser.HasPermission("Games", "view")) tabMain.TabPages.Remove(tabGames);
            if (!CurrentUser.HasPermission("Catalogs", "view")) tabMain.TabPages.Remove(tabCustomers); // tabCustomers в дизайнере
        }

        private void MainFormSeller_Load(object sender, EventArgs e)
        {
            // Безопасный выбор вкладки
            if (tabMain.TabPages.Contains(tabOrders)) tabMain.SelectedTab = tabOrders;
            else if (tabMain.TabPages.Count > 0) tabMain.SelectedTab = tabMain.TabPages[0];

            if (tabMain.SelectedTab == tabOrders && (ordersForm == null || ordersForm.IsDisposed))
            {
                ordersForm = new OrdersListForm();
                LoadFormInTab(ordersForm, tabOrders);
            }
        }

        private void LoadFormInTab(Form form, TabPage page)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            page.Controls.Add(form);
            form.Show();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabMain.SelectedTab == tabOrders)
                {
                    if (ordersForm == null || ordersForm.IsDisposed)
                    {
                        ordersForm = new OrdersListForm();
                        LoadFormInTab(ordersForm, tabOrders);
                    }
                    else ordersForm.RefreshData();
                }
                else if (tabMain.SelectedTab == tabGames)
                {
                    if (gamesForm == null || gamesForm.IsDisposed)
                    {
                        gamesForm = new GamesForm(false);
                        LoadFormInTab(gamesForm, tabGames);
                    }
                    else gamesForm.RefreshData();
                }
                else if (tabMain.SelectedTab == tabCustomers)
                {
                    if (catalogsForm == null || catalogsForm.IsDisposed)
                    {
                        catalogsForm = new CatalogsForm(1);
                        LoadFormInTab(catalogsForm, tabCustomers);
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