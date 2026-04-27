namespace ReformerDataToEmployees
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.pnlTop     = new System.Windows.Forms.Panel();
            this.rbData1    = new System.Windows.Forms.RadioButton();
            this.rbData2    = new System.Windows.Forms.RadioButton();
            this.lblSource  = new System.Windows.Forms.Label();
            this.btnRun     = new System.Windows.Forms.Button();
            this.dgv        = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlAddItem = new System.Windows.Forms.Panel();
            this.lblAddTitle   = new System.Windows.Forms.Label();
            this.lblName       = new System.Windows.Forms.Label();
            this.txtName       = new System.Windows.Forms.TextBox();
            this.lblSurnameAdd = new System.Windows.Forms.Label();
            this.txtSurname    = new System.Windows.Forms.TextBox();
            this.lblAmount     = new System.Windows.Forms.Label();
            this.txtAmount     = new System.Windows.Forms.TextBox();
            this.lblMonth      = new System.Windows.Forms.Label();
            this.cmbMonth      = new System.Windows.Forms.ComboBox();
            this.btnAddItem    = new System.Windows.Forms.Button();
            this.lblStatus     = new System.Windows.Forms.Label();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlAddItem.SuspendLayout();
            this.SuspendLayout();

            // ── pnlTop ────────────────────────────────────────────────────────
            this.pnlTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSource, this.rbData1, this.rbData2, this.btnRun });
            this.pnlTop.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height  = 44;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);

            // lblSource
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(8, 14);
            this.lblSource.Text     = "Источник данных:";

            // rbData1
            this.rbData1.AutoSize = true;
            this.rbData1.Location = new System.Drawing.Point(130, 12);
            this.rbData1.Text     = "Data1.xml";
            this.rbData1.Checked  = true;
            this.rbData1.CheckedChanged += new System.EventHandler(this.rbData_CheckedChanged);

            // rbData2
            this.rbData2.AutoSize = true;
            this.rbData2.Location = new System.Drawing.Point(230, 12);
            this.rbData2.Text     = "Data2.xml";
            this.rbData2.CheckedChanged += new System.EventHandler(this.rbData_CheckedChanged);

            // btnRun
            this.btnRun.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRun.Location  = new System.Drawing.Point(692, 8);
            this.btnRun.Size      = new System.Drawing.Size(190, 28);
            this.btnRun.Text      = "▶  Запуск";
            this.btnRun.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);

            // ── dgv (DataGridView) ────────────────────────────────────────────
            this.dgv.Anchor = System.Windows.Forms.AnchorStyles.Top
                            | System.Windows.Forms.AnchorStyles.Bottom
                            | System.Windows.Forms.AnchorStyles.Left
                            | System.Windows.Forms.AnchorStyles.Right;
            this.dgv.Location             = new System.Drawing.Point(8, 48);
            this.dgv.Size                 = new System.Drawing.Size(876, 380);
            this.dgv.AllowUserToAddRows   = false;
            this.dgv.AllowUserToDeleteRows= false;
            this.dgv.ReadOnly             = true;
            this.dgv.SelectionMode        = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode  = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.RowHeadersVisible    = false;
            this.dgv.BackgroundColor      = System.Drawing.SystemColors.Window;
            this.dgv.BorderStyle          = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // ── lblSummary ────────────────────────────────────────────────────
            this.lblSummary.Anchor   = System.Windows.Forms.AnchorStyles.Bottom
                                     | System.Windows.Forms.AnchorStyles.Left
                                     | System.Windows.Forms.AnchorStyles.Right;
            this.lblSummary.Location = new System.Drawing.Point(8, 432);
            this.lblSummary.Size     = new System.Drawing.Size(876, 20);
            this.lblSummary.Font     = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblSummary.Text     = "";

            // ── lblStatus ─────────────────────────────────────────────────────
            this.lblStatus.Anchor   = System.Windows.Forms.AnchorStyles.Bottom
                                    | System.Windows.Forms.AnchorStyles.Right;
            this.lblStatus.Location = new System.Drawing.Point(700, 456);
            this.lblStatus.Size     = new System.Drawing.Size(184, 18);
            this.lblStatus.TextAlign= System.Drawing.ContentAlignment.MiddleRight;
            this.lblStatus.Text     = "";

            // ── pnlAddItem ────────────────────────────────────────────────────
            this.pnlAddItem.Anchor = System.Windows.Forms.AnchorStyles.Bottom
                                   | System.Windows.Forms.AnchorStyles.Left
                                   | System.Windows.Forms.AnchorStyles.Right;
            this.pnlAddItem.Location  = new System.Drawing.Point(8, 456);
            this.pnlAddItem.Size      = new System.Drawing.Size(876, 60);
            this.pnlAddItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddItem.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblAddTitle, this.lblName, this.txtName,
                this.lblSurnameAdd, this.txtSurname,
                this.lblAmount, this.txtAmount,
                this.lblMonth, this.cmbMonth,
                this.btnAddItem });

            // lblAddTitle
            this.lblAddTitle.AutoSize = true;
            this.lblAddTitle.Location = new System.Drawing.Point(4, 4);
            this.lblAddTitle.Font     = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblAddTitle.Text     = "Добавить запись в Data1.xml:";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(4, 30);
            this.lblName.Text     = "Имя";

            // txtName
            this.txtName.Location = new System.Drawing.Point(34, 27);
            this.txtName.Size     = new System.Drawing.Size(110, 22);

            // lblSurnameAdd
            this.lblSurnameAdd.AutoSize = true;
            this.lblSurnameAdd.Location = new System.Drawing.Point(152, 30);
            this.lblSurnameAdd.Text     = "Фамилия";

            // txtSurname
            this.txtSurname.Location = new System.Drawing.Point(208, 27);
            this.txtSurname.Size     = new System.Drawing.Size(110, 22);

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(328, 30);
            this.lblAmount.Text     = "Сумма";

            // txtAmount
            this.txtAmount.Location = new System.Drawing.Point(374, 27);
            this.txtAmount.Size     = new System.Drawing.Size(90, 22);

            // lblMonth
            this.lblMonth.AutoSize = true;
            this.lblMonth.Location = new System.Drawing.Point(474, 30);
            this.lblMonth.Text     = "Месяц";

            // cmbMonth
            this.cmbMonth.Location         = new System.Drawing.Point(516, 27);
            this.cmbMonth.Size             = new System.Drawing.Size(110, 22);
            this.cmbMonth.DropDownStyle    = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // btnAddItem
            this.btnAddItem.Location = new System.Drawing.Point(638, 25);
            this.btnAddItem.Size     = new System.Drawing.Size(220, 26);
            this.btnAddItem.Text     = "Добавить и пересчитать";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);

            // ── MainForm ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(892, 524);
            this.MinimumSize         = new System.Drawing.Size(700, 500);
            this.Text                = "Контур.Реформатор — тестовое задание";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlAddItem);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlAddItem.ResumeLayout(false);
            this.pnlAddItem.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel      pnlTop;
        private System.Windows.Forms.Label      lblSource;
        private System.Windows.Forms.RadioButton rbData1;
        private System.Windows.Forms.RadioButton rbData2;
        private System.Windows.Forms.Button     btnRun;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label      lblSummary;
        private System.Windows.Forms.Label      lblStatus;
        private System.Windows.Forms.Panel      pnlAddItem;
        private System.Windows.Forms.Label      lblAddTitle;
        private System.Windows.Forms.Label      lblName;
        private System.Windows.Forms.TextBox    txtName;
        private System.Windows.Forms.Label      lblSurnameAdd;
        private System.Windows.Forms.TextBox    txtSurname;
        private System.Windows.Forms.Label      lblAmount;
        private System.Windows.Forms.TextBox    txtAmount;
        private System.Windows.Forms.Label      lblMonth;
        private System.Windows.Forms.ComboBox   cmbMonth;
        private System.Windows.Forms.Button     btnAddItem;
    }
}
