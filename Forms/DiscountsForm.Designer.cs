namespace BoardGame_Store
{
    partial class DiscountsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiscountsForm));

            // Главный контейнер
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();

            // --- Блок 1: Скидки от суммы ---
            this.grpSum = new System.Windows.Forms.GroupBox();
            this.tlpSum = new System.Windows.Forms.TableLayoutPanel();
            this.lblSum1 = new System.Windows.Forms.Label();
            this.lblSum2 = new System.Windows.Forms.Label();
            this.lblSum3 = new System.Windows.Forms.Label();

            // --- Блок 2: Праздничные скидки ---
            this.grpSeason = new System.Windows.Forms.GroupBox();
            this.tlpSeason = new System.Windows.Forms.TableLayoutPanel();
            this.lblSeason1 = new System.Windows.Forms.Label();
            this.lblSeason2 = new System.Windows.Forms.Label();

            // --- Блок 3: Правила ---
            this.grpRules = new System.Windows.Forms.GroupBox();
            this.tlpRules = new System.Windows.Forms.TableLayoutPanel();
            this.lblRule1 = new System.Windows.Forms.Label();
            this.lblRule2 = new System.Windows.Forms.Label();
            this.lblRule3 = new System.Windows.Forms.Label();
            this.lblRule4 = new System.Windows.Forms.Label();

            // --- Блок 4: Пример ---
            this.grpExample = new System.Windows.Forms.GroupBox();
            this.tlpExample = new System.Windows.Forms.TableLayoutPanel();
            this.lblExample = new System.Windows.Forms.Label();

            this.mainTable.SuspendLayout();
            this.grpSum.SuspendLayout();
            this.tlpSum.SuspendLayout();
            this.grpSeason.SuspendLayout();
            this.tlpSeason.SuspendLayout();
            this.grpRules.SuspendLayout();
            this.tlpRules.SuspendLayout();
            this.grpExample.SuspendLayout();
            this.tlpExample.SuspendLayout();
            this.SuspendLayout();

            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 1;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.Controls.Add(this.grpSum, 0, 0);
            this.mainTable.Controls.Add(this.grpSeason, 0, 1);
            this.mainTable.Controls.Add(this.grpRules, 0, 2);
            this.mainTable.Controls.Add(this.grpExample, 0, 3);
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Location = new System.Drawing.Point(0, 0);
            this.mainTable.Name = "mainTable";
            this.mainTable.Padding = new System.Windows.Forms.Padding(15);
            this.mainTable.RowCount = 4;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.mainTable.Size = new System.Drawing.Size(600, 550);
            this.mainTable.TabIndex = 0;

            // 
            // grpSum
            // 
            this.grpSum.Controls.Add(this.tlpSum);
            this.grpSum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSum.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.grpSum.Name = "grpSum";
            this.grpSum.Padding = new System.Windows.Forms.Padding(10);
            this.grpSum.TabIndex = 0;
            this.grpSum.TabStop = false;
            this.grpSum.Text = "Скидки от суммы заказа";

            // tlpSum
            this.tlpSum.ColumnCount = 1;
            this.tlpSum.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSum.Controls.Add(this.lblSum1, 0, 0);
            this.tlpSum.Controls.Add(this.lblSum2, 0, 1);
            this.tlpSum.Controls.Add(this.lblSum3, 0, 2);
            this.tlpSum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSum.Location = new System.Drawing.Point(10, 25);
            this.tlpSum.Name = "tlpSum";
            this.tlpSum.RowCount = 3;
            this.tlpSum.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpSum.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpSum.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpSum.Size = new System.Drawing.Size(580, 105);
            this.tlpSum.TabIndex = 0;

            this.lblSum1.AutoSize = true;
            this.lblSum1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSum1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSum1.Name = "lblSum1";
            this.lblSum1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSum2.AutoSize = true;
            this.lblSum2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSum2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSum2.Name = "lblSum2";
            this.lblSum2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSum3.AutoSize = true;
            this.lblSum3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSum3.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSum3.Name = "lblSum3";
            this.lblSum3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // grpSeason
            // 
            this.grpSeason.Controls.Add(this.tlpSeason);
            this.grpSeason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSeason.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.grpSeason.Name = "grpSeason";
            this.grpSeason.Padding = new System.Windows.Forms.Padding(10);
            this.grpSeason.TabIndex = 1;
            this.grpSeason.TabStop = false;
            this.grpSeason.Text = "Праздничные скидки";

            this.tlpSeason.ColumnCount = 1;
            this.tlpSeason.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSeason.Controls.Add(this.lblSeason1, 0, 0);
            this.tlpSeason.Controls.Add(this.lblSeason2, 0, 1);
            this.tlpSeason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSeason.Location = new System.Drawing.Point(10, 25);
            this.tlpSeason.Name = "tlpSeason";
            this.tlpSeason.RowCount = 2;
            this.tlpSeason.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSeason.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSeason.Size = new System.Drawing.Size(580, 105);
            this.tlpSeason.TabIndex = 0;

            this.lblSeason1.AutoSize = true;
            this.lblSeason1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSeason1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSeason1.Name = "lblSeason1";
            this.lblSeason1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSeason2.AutoSize = true;
            this.lblSeason2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSeason2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSeason2.Name = "lblSeason2";
            this.lblSeason2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // grpRules
            // 
            this.grpRules.Controls.Add(this.tlpRules);
            this.grpRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRules.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.grpRules.Name = "grpRules";
            this.grpRules.Padding = new System.Windows.Forms.Padding(10);
            this.grpRules.TabIndex = 2;
            this.grpRules.TabStop = false;
            this.grpRules.Text = "Правила применения";

            this.tlpRules.ColumnCount = 1;
            this.tlpRules.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRules.Controls.Add(this.lblRule1, 0, 0);
            this.tlpRules.Controls.Add(this.lblRule2, 0, 1);
            this.tlpRules.Controls.Add(this.lblRule3, 0, 2);
            this.tlpRules.Controls.Add(this.lblRule4, 0, 3);
            this.tlpRules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRules.Location = new System.Drawing.Point(10, 25);
            this.tlpRules.Name = "tlpRules";
            this.tlpRules.RowCount = 4;
            this.tlpRules.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRules.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRules.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRules.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRules.Size = new System.Drawing.Size(580, 105);
            this.tlpRules.TabIndex = 0;

            this.lblRule1.AutoSize = true;
            this.lblRule1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRule1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRule1.Name = "lblRule1";
            this.lblRule1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblRule2.AutoSize = true;
            this.lblRule2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRule2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRule2.Name = "lblRule2";
            this.lblRule2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblRule3.AutoSize = true;
            this.lblRule3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRule3.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRule3.Name = "lblRule3";
            this.lblRule3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblRule4.AutoSize = true;
            this.lblRule4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRule4.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRule4.Name = "lblRule4";
            this.lblRule4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // grpExample
            // 
            this.grpExample.Controls.Add(this.tlpExample);
            this.grpExample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpExample.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.grpExample.Name = "grpExample";
            this.grpExample.Padding = new System.Windows.Forms.Padding(10);
            this.grpExample.TabIndex = 3;
            this.grpExample.TabStop = false;
            this.grpExample.Text = "Пример расчета";

            this.tlpExample.ColumnCount = 1;
            this.tlpExample.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpExample.Controls.Add(this.lblExample, 0, 0);
            this.tlpExample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpExample.Location = new System.Drawing.Point(10, 25);
            this.tlpExample.Name = "tlpExample";
            this.tlpExample.RowCount = 1;
            this.tlpExample.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpExample.Size = new System.Drawing.Size(580, 105);
            this.tlpExample.TabIndex = 0;

            this.lblExample.AutoSize = true;
            this.lblExample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExample.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblExample.Name = "lblExample";
            this.lblExample.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // 
            // DiscountsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(600, 550);
            this.Controls.Add(this.mainTable);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ControlBox = false;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(600, 550);
            this.Name = "DiscountsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Система скидок";
            this.Load += new System.EventHandler(this.DiscountsForm_Load);
            this.Resize += new System.EventHandler(this.DiscountsForm_Resize);

            this.mainTable.ResumeLayout(false);
            this.grpSum.ResumeLayout(false);
            this.tlpSum.ResumeLayout(false);
            this.tlpSum.PerformLayout();
            this.grpSeason.ResumeLayout(false);
            this.tlpSeason.ResumeLayout(false);
            this.tlpSeason.PerformLayout();
            this.grpRules.ResumeLayout(false);
            this.tlpRules.ResumeLayout(false);
            this.tlpRules.PerformLayout();
            this.grpExample.ResumeLayout(false);
            this.tlpExample.ResumeLayout(false);
            this.tlpExample.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel mainTable;
        private System.Windows.Forms.GroupBox grpSum;
        private System.Windows.Forms.TableLayoutPanel tlpSum;
        private System.Windows.Forms.Label lblSum1;
        private System.Windows.Forms.Label lblSum2;
        private System.Windows.Forms.Label lblSum3;
        private System.Windows.Forms.GroupBox grpSeason;
        private System.Windows.Forms.TableLayoutPanel tlpSeason;
        private System.Windows.Forms.Label lblSeason1;
        private System.Windows.Forms.Label lblSeason2;
        private System.Windows.Forms.GroupBox grpRules;
        private System.Windows.Forms.TableLayoutPanel tlpRules;
        private System.Windows.Forms.Label lblRule1;
        private System.Windows.Forms.Label lblRule2;
        private System.Windows.Forms.Label lblRule3;
        private System.Windows.Forms.Label lblRule4;
        private System.Windows.Forms.GroupBox grpExample;
        private System.Windows.Forms.TableLayoutPanel tlpExample;
        private System.Windows.Forms.Label lblExample;
    }
}