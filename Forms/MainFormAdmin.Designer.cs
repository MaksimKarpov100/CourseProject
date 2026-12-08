namespace BoardGame_Store
{
    partial class MainFormAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFormAdmin));
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.tabGames = new System.Windows.Forms.TabPage();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.tabCatalogs = new System.Windows.Forms.TabPage();
            this.tabDiscounts = new System.Windows.Forms.TabPage();
            this.tabSpecial = new System.Windows.Forms.TabPage();
            this.panelTop.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Firebrick;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblUserInfo);
            this.panelTop.Controls.Add(this.btnExit);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1024, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Trebuchet MS", 16F, System.Drawing.FontStyle.Bold); // ВОЗВРАЩЕН BOLD
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(276, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Магазин настольных игр";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.White;
            this.lblUserInfo.Location = new System.Drawing.Point(550, 22); // СДВИНУЛИ ЛЕВЕЕ (было 750)
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(105, 20);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "Пользователь";
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.Maroon;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold); // СМЕНИЛИ ШРИФТ (был Trebuchet MS)
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(964, 12);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(44, 36);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "✕"; // ЗАМЕНИЛИ ЭМОДЗИ НА СТАНДАРТНЫЙ СИМВОЛ
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabOrders);
            this.tabMain.Controls.Add(this.tabGames);
            this.tabMain.Controls.Add(this.tabUsers);
            this.tabMain.Controls.Add(this.tabCatalogs);
            this.tabMain.Controls.Add(this.tabDiscounts);
            this.tabMain.Controls.Add(this.tabSpecial);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Bold); // ВОЗВРАЩЕН BOLD
            this.tabMain.Location = new System.Drawing.Point(0, 60);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1024, 708);
            this.tabMain.TabIndex = 1;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tabOrders
            // 
            this.tabOrders.Location = new System.Drawing.Point(4, 27);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabOrders.Size = new System.Drawing.Size(1016, 677);
            this.tabOrders.TabIndex = 0;
            this.tabOrders.Text = "📦 Заказы";
            // 
            // tabGames
            // 
            this.tabGames.Location = new System.Drawing.Point(4, 27);
            this.tabGames.Name = "tabGames";
            this.tabGames.Size = new System.Drawing.Size(1016, 677);
            this.tabGames.TabIndex = 1;
            this.tabGames.Text = "🎮 Товары";
            // 
            // tabUsers
            // 
            this.tabUsers.Location = new System.Drawing.Point(4, 27);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(1016, 677);
            this.tabUsers.TabIndex = 2;
            this.tabUsers.Text = "👥 Пользователи";
            // 
            // tabCatalogs
            // 
            this.tabCatalogs.Location = new System.Drawing.Point(4, 27);
            this.tabCatalogs.Name = "tabCatalogs";
            this.tabCatalogs.Size = new System.Drawing.Size(1016, 677);
            this.tabCatalogs.TabIndex = 3;
            this.tabCatalogs.Text = "🏷️ Справочники";
            // 
            // tabDiscounts
            // 
            this.tabDiscounts.Location = new System.Drawing.Point(4, 27);
            this.tabDiscounts.Name = "tabDiscounts";
            this.tabDiscounts.Size = new System.Drawing.Size(1016, 677);
            this.tabDiscounts.TabIndex = 4;
            this.tabDiscounts.Text = "💰 Скидки";
            // 
            // tabSpecial
            // 
            this.tabSpecial.Location = new System.Drawing.Point(4, 27);
            this.tabSpecial.Name = "tabSpecial";
            this.tabSpecial.Size = new System.Drawing.Size(1016, 677);
            this.tabSpecial.TabIndex = 5;
            this.tabSpecial.Text = "⚙️ Специальные возможности";
            // 
            // MainFormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 768); // РАЗМЕР 1024х768
            this.ControlBox = false;
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1024, 768); // ФИКСИРУЕМ РАЗМЕР
            this.Name = "MainFormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Board Game Store — Администратор";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.TabPage tabGames;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabCatalogs;
        private System.Windows.Forms.TabPage tabDiscounts;
        private System.Windows.Forms.TabPage tabSpecial;
    }
}