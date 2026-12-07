using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using BoardGame_Store.Helpers; // Обязательно для BackupHelper

namespace BoardGame_Store
{
    public partial class MainFormAdmin : Form
    {
        private OrdersListForm ordersForm;
        private GamesForm gamesForm;
        private UsersForm usersForm;
        private CatalogsForm catalogsForm;
        private DiscountsForm discountsForm;
        private SpecialForm specialForm;

        private Timer inactivityTimer;
        private int inactivitySeconds = 0;
        private const int TimeoutLimit = 300; // 5 минут
        private bool isLoggingOut = false;

        public MainFormAdmin()
        {
            InitializeComponent();

            lblUserInfo.Text = CurrentUser.FullName + " (" + CurrentUser.Role + ")";
            tabMain.SelectedTab = tabOrders;

            if (ordersForm == null || ordersForm.IsDisposed)
            {
                ordersForm = new OrdersListForm();
                LoadFormInTab(ordersForm, tabOrders);
            }

            SetupInactivityTimer();

            // Автобэкап при входе в фоне
            Task.Run(() => MakeAutoBackup("вход"));
        }

        // Метод авто-бэкапа
        private void MakeAutoBackup(string reason)
        {
            try
            {
                string backupFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BoardGameStore_Backups");
                if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);

                string fileName = $"auto_backup_{reason}_{DateTime.Now:yyyyMMdd_HHmmss}.sql";
                string filePath = Path.Combine(backupFolder, fileName);

                BackupHelper helper = new BackupHelper();
                helper.CreateBackup(filePath, out string _);
            }
            catch { }
        }

        private void SetupInactivityTimer()
        {
            inactivityTimer = new Timer();
            inactivityTimer.Interval = 1000;
            inactivityTimer.Tick += InactivityTimer_Tick;
            inactivityTimer.Start();

            this.MouseMove += ResetInactivity;
            this.KeyDown += ResetInactivity;
            this.MouseClick += ResetInactivity;
            this.KeyPress += ResetInactivity;
        }

        private void ResetInactivity(object sender, EventArgs e) { inactivitySeconds = 0; }

        private void InactivityTimer_Tick(object sender, EventArgs e)
        {
            inactivitySeconds++;
            if (inactivitySeconds >= TimeoutLimit)
            {
                inactivityTimer.Stop();
                MessageBox.Show("Сеанс завершен из-за неактивности (5 минут бездействия).", "Автоматический выход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isLoggingOut = true;
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageHelper.AskConfirm("Вы уверены, что хотите выйти из системы?") == true)
            {
                MakeAutoBackup("выход"); // Автобэкап при выходе
                isLoggingOut = true;
                this.Close();
            }
        }

        // Перехват закрытия через крестик, чтобы сделать бэкап
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                MakeAutoBackup("выход");
                isLoggingOut = true;
            }
            base.OnFormClosing(e);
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
                if (c.Name == "btnBack") c.Visible = false;
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabMain.SelectedTab == tabOrders)
                {
                    if (ordersForm == null || ordersForm.IsDisposed) { ordersForm = new OrdersListForm(); LoadFormInTab(ordersForm, tabOrders); }
                    else { ordersForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabGames)
                {
                    if (gamesForm == null || gamesForm.IsDisposed) { gamesForm = new GamesForm(false); LoadFormInTab(gamesForm, tabGames); }
                    else { gamesForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabUsers)
                {
                    if (usersForm == null || usersForm.IsDisposed) { usersForm = new UsersForm(); LoadFormInTab(usersForm, tabUsers); }
                    else { usersForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabCatalogs)
                {
                    if (catalogsForm == null || catalogsForm.IsDisposed) { catalogsForm = new CatalogsForm(0); LoadFormInTab(catalogsForm, tabCatalogs); }
                    else { catalogsForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabDiscounts)
                {
                    if (discountsForm == null || discountsForm.IsDisposed) { discountsForm = new DiscountsForm(); LoadFormInTab(discountsForm, tabDiscounts); }
                }
                else if (tabMain.SelectedTab == tabSpecial)
                {
                    if (specialForm == null || specialForm.IsDisposed) { specialForm = new SpecialForm(); LoadFormInTab(specialForm, tabSpecial); }
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка при переключении вкладки: " + ex.Message); }
        }
    }
}