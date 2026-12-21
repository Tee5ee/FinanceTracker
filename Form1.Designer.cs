namespace SemestralkaPrvniIterace
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnFilter = new Button();
            logTable = new DataGridView();
            labelTotalReports = new Label();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelRevenue = new Panel();
            panelCost = new Panel();
            panelSavings = new Panel();
            comboBoxType = new ComboBox();
            comboBoxMonth = new ComboBox();
            comboBoxCatebory = new ComboBox();
            souborToolStripMenuItem = new ToolStripMenuItem();
            nováTransakceToolStripMenuItem = new ToolStripMenuItem();
            uložitToolStripMenuItem = new ToolStripMenuItem();
            exportovatDoCSVToolStripMenuItem = new ToolStripMenuItem();
            ukončitToolStripMenuItem = new ToolStripMenuItem();
            nástrojeToolStripMenuItem = new ToolStripMenuItem();
            správaKategoriíToolStripMenuItem = new ToolStripMenuItem();
            obnovitDataToolStripMenuItem = new ToolStripMenuItem();
            resetovatFiltryToolStripMenuItem = new ToolStripMenuItem();
            vymazatVšeToolStripMenuItem = new ToolStripMenuItem();
            nápovědaToolStripMenuItem = new ToolStripMenuItem();
            oAplikaciToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            ((System.ComponentModel.ISupportInitialize)logTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 529);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Přidat transakci";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(158, 529);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(258, 529);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 181);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 4;
            label2.Text = "Měsíc:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(231, 181);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 5;
            label3.Text = "Kategorie:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(461, 181);
            label4.Name = "label4";
            label4.Size = new Size(35, 20);
            label4.TabIndex = 6;
            label4.Text = "Typ:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(649, 177);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(105, 29);
            btnFilter.TabIndex = 7;
            btnFilter.Text = "Filtrovat";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += button1_Click;
            // 
            // logTable
            // 
            logTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            logTable.Location = new Point(12, 216);
            logTable.Name = "logTable";
            logTable.RowHeadersWidth = 51;
            logTable.Size = new Size(732, 300);
            logTable.TabIndex = 8;
            logTable.CellContentClick += logTable_CellContentClick;
            // 
            // labelTotalReports
            // 
            labelTotalReports.AutoSize = true;
            labelTotalReports.Location = new Point(1020, 538);
            labelTotalReports.Margin = new Padding(3, 0, 10, 0);
            labelTotalReports.Name = "labelTotalReports";
            labelTotalReports.Size = new Size(50, 20);
            labelTotalReports.TabIndex = 9;
            labelTotalReports.Text = "label5";
            labelTotalReports.TextAlign = ContentAlignment.MiddleRight;
            labelTotalReports.Click += label5_Click;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(770, 216);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(300, 300);
            chart1.TabIndex = 10;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // panelRevenue
            // 
            panelRevenue.Location = new Point(12, 42);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(350, 125);
            panelRevenue.TabIndex = 12;
            panelRevenue.Paint += panelRevenue_Paint_1;
            // 
            // panelCost
            // 
            panelCost.Location = new Point(368, 42);
            panelCost.Name = "panelCost";
            panelCost.Size = new Size(350, 125);
            panelCost.TabIndex = 13;
            panelCost.Paint += panelCost_Paint;
            // 
            // panelSavings
            // 
            panelSavings.Location = new Point(724, 42);
            panelSavings.Name = "panelSavings";
            panelSavings.Size = new Size(350, 125);
            panelSavings.TabIndex = 14;
            panelSavings.Paint += panelSavings_Paint;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(502, 178);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(141, 28);
            comboBoxType.TabIndex = 16;
            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            // 
            // comboBoxMonth
            // 
            comboBoxMonth.FormattingEnabled = true;
            comboBoxMonth.Location = new Point(84, 178);
            comboBoxMonth.Name = "comboBoxMonth";
            comboBoxMonth.Size = new Size(141, 28);
            comboBoxMonth.TabIndex = 17;
            comboBoxMonth.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBoxCatebory
            // 
            comboBoxCatebory.FormattingEnabled = true;
            comboBoxCatebory.Location = new Point(314, 178);
            comboBoxCatebory.Name = "comboBoxCatebory";
            comboBoxCatebory.Size = new Size(141, 28);
            comboBoxCatebory.TabIndex = 18;
            comboBoxCatebory.SelectedIndexChanged += comboBoxCatebory_SelectedIndexChanged;
            // 
            // souborToolStripMenuItem
            // 
            souborToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nováTransakceToolStripMenuItem, uložitToolStripMenuItem, exportovatDoCSVToolStripMenuItem, ukončitToolStripMenuItem });
            souborToolStripMenuItem.Name = "souborToolStripMenuItem";
            souborToolStripMenuItem.Size = new Size(71, 24);
            souborToolStripMenuItem.Text = "Soubor";
            souborToolStripMenuItem.Click += souborToolStripMenuItem_Click;
            // 
            // nováTransakceToolStripMenuItem
            // 
            nováTransakceToolStripMenuItem.Name = "nováTransakceToolStripMenuItem";
            nováTransakceToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            nováTransakceToolStripMenuItem.Size = new Size(266, 26);
            nováTransakceToolStripMenuItem.Text = "Nová transakce";
            nováTransakceToolStripMenuItem.Click += nováTransakceToolStripMenuItem_Click;
            // 
            // uložitToolStripMenuItem
            // 
            uložitToolStripMenuItem.Name = "uložitToolStripMenuItem";
            uložitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            uložitToolStripMenuItem.Size = new Size(266, 26);
            uložitToolStripMenuItem.Text = "Uložit";
            uložitToolStripMenuItem.Click += uložitToolStripMenuItem_Click;
            // 
            // exportovatDoCSVToolStripMenuItem
            // 
            exportovatDoCSVToolStripMenuItem.Name = "exportovatDoCSVToolStripMenuItem";
            exportovatDoCSVToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            exportovatDoCSVToolStripMenuItem.Size = new Size(266, 26);
            exportovatDoCSVToolStripMenuItem.Text = "Exportovat do CSV";
            exportovatDoCSVToolStripMenuItem.Click += exportovatDoCSVToolStripMenuItem_Click;
            // 
            // ukončitToolStripMenuItem
            // 
            ukončitToolStripMenuItem.Name = "ukončitToolStripMenuItem";
            ukončitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            ukončitToolStripMenuItem.Size = new Size(266, 26);
            ukončitToolStripMenuItem.Text = "Ukončit";
            ukončitToolStripMenuItem.Click += ukončitToolStripMenuItem_Click;
            // 
            // nástrojeToolStripMenuItem
            // 
            nástrojeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { správaKategoriíToolStripMenuItem, obnovitDataToolStripMenuItem, resetovatFiltryToolStripMenuItem, vymazatVšeToolStripMenuItem });
            nástrojeToolStripMenuItem.Name = "nástrojeToolStripMenuItem";
            nástrojeToolStripMenuItem.Size = new Size(79, 24);
            nástrojeToolStripMenuItem.Text = "Nástroje";
            nástrojeToolStripMenuItem.Click += nástrojeToolStripMenuItem_Click;
            // 
            // správaKategoriíToolStripMenuItem
            // 
            správaKategoriíToolStripMenuItem.Name = "správaKategoriíToolStripMenuItem";
            správaKategoriíToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.K;
            správaKategoriíToolStripMenuItem.Size = new Size(279, 26);
            správaKategoriíToolStripMenuItem.Text = "Správa kategorií";
            správaKategoriíToolStripMenuItem.Click += správaKategoriíToolStripMenuItem_Click;
            // 
            // obnovitDataToolStripMenuItem
            // 
            obnovitDataToolStripMenuItem.Name = "obnovitDataToolStripMenuItem";
            obnovitDataToolStripMenuItem.ShortcutKeys = Keys.F5;
            obnovitDataToolStripMenuItem.Size = new Size(279, 26);
            obnovitDataToolStripMenuItem.Text = "Obnovit data";
            obnovitDataToolStripMenuItem.Click += obnovitDataToolStripMenuItem_Click;
            // 
            // resetovatFiltryToolStripMenuItem
            // 
            resetovatFiltryToolStripMenuItem.Name = "resetovatFiltryToolStripMenuItem";
            resetovatFiltryToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            resetovatFiltryToolStripMenuItem.Size = new Size(279, 26);
            resetovatFiltryToolStripMenuItem.Text = "Resetovat filtry";
            resetovatFiltryToolStripMenuItem.Click += resetovatFiltryToolStripMenuItem_Click;
            // 
            // vymazatVšeToolStripMenuItem
            // 
            vymazatVšeToolStripMenuItem.Name = "vymazatVšeToolStripMenuItem";
            vymazatVšeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Delete;
            vymazatVšeToolStripMenuItem.Size = new Size(279, 26);
            vymazatVšeToolStripMenuItem.Text = "Vymazat vše";
            vymazatVšeToolStripMenuItem.Click += vymazatVšeToolStripMenuItem_Click;
            // 
            // nápovědaToolStripMenuItem
            // 
            nápovědaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { oAplikaciToolStripMenuItem });
            nápovědaToolStripMenuItem.Name = "nápovědaToolStripMenuItem";
            nápovědaToolStripMenuItem.Size = new Size(92, 24);
            nápovědaToolStripMenuItem.Text = "Nápověda";
            nápovědaToolStripMenuItem.Click += nápovědaToolStripMenuItem_Click;
            // 
            // oAplikaciToolStripMenuItem
            // 
            oAplikaciToolStripMenuItem.Name = "oAplikaciToolStripMenuItem";
            oAplikaciToolStripMenuItem.ShortcutKeys = Keys.F1;
            oAplikaciToolStripMenuItem.Size = new Size(224, 26);
            oAplikaciToolStripMenuItem.Text = "O aplikaci";
            oAplikaciToolStripMenuItem.Click += oAplikaciToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { souborToolStripMenuItem, nástrojeToolStripMenuItem, nápovědaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1082, 28);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 573);
            Controls.Add(comboBoxCatebory);
            Controls.Add(comboBoxMonth);
            Controls.Add(comboBoxType);
            Controls.Add(panelSavings);
            Controls.Add(panelCost);
            Controls.Add(panelRevenue);
            Controls.Add(chart1);
            Controls.Add(labelTotalReports);
            Controls.Add(logTable);
            Controls.Add(btnFilter);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Správa osobních finací";
            ((System.ComponentModel.ISupportInitialize)logTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnFilter;
        private DataGridView logTable;
        private Label labelTotalReports;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Panel panelRevenue;
        private Panel panelCost;
        private Panel panelSavings;
        private ComboBox comboBoxType;
        private ComboBox comboBoxMonth;
        private ComboBox comboBoxCatebory;
        private ToolStripMenuItem souborToolStripMenuItem;
        private ToolStripMenuItem nováTransakceToolStripMenuItem;
        private ToolStripMenuItem uložitToolStripMenuItem;
        private ToolStripMenuItem exportovatDoCSVToolStripMenuItem;
        private ToolStripMenuItem ukončitToolStripMenuItem;
        private ToolStripMenuItem nástrojeToolStripMenuItem;
        private ToolStripMenuItem správaKategoriíToolStripMenuItem;
        private ToolStripMenuItem obnovitDataToolStripMenuItem;
        private ToolStripMenuItem resetovatFiltryToolStripMenuItem;
        private ToolStripMenuItem vymazatVšeToolStripMenuItem;
        private ToolStripMenuItem nápovědaToolStripMenuItem;
        private ToolStripMenuItem oAplikaciToolStripMenuItem;
        private MenuStrip menuStrip1;
    }
}
