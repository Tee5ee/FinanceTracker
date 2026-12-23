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
            pictureBox3 = new PictureBox();
            labelTotalRevenue = new Label();
            label5 = new Label();
            panelCost = new Panel();
            pictureBox1 = new PictureBox();
            labelTotalCost = new Label();
            label6 = new Label();
            panelSavings = new Panel();
            pictureBox2 = new PictureBox();
            labelTotalSavings = new Label();
            label7 = new Label();
            comboBoxType = new ComboBox();
            comboBoxMonth = new ComboBox();
            comboBoxCategory = new ComboBox();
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
            panel1 = new Panel();
            label8 = new Label();
            textBoxCostTo = new TextBox();
            textBoxCostFrom = new TextBox();
            label1 = new Label();
            labelEventDialog = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)logTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            panelRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panelCost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelSavings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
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
            label2.Location = new Point(9, 9);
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
            label3.Location = new Point(317, 9);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 5;
            label3.Text = "Kategorie:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(175, 9);
            label4.Name = "label4";
            label4.Size = new Size(35, 20);
            label4.TabIndex = 6;
            label4.Text = "Typ:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(887, 5);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(165, 29);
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
            logTable.Size = new Size(751, 300);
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
            chart1.Location = new Point(6, 26);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(289, 267);
            chart1.TabIndex = 10;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // panelRevenue
            // 
            panelRevenue.BorderStyle = BorderStyle.FixedSingle;
            panelRevenue.Controls.Add(pictureBox3);
            panelRevenue.Controls.Add(labelTotalRevenue);
            panelRevenue.Controls.Add(label5);
            panelRevenue.Location = new Point(12, 42);
            panelRevenue.Name = "panelRevenue";
            panelRevenue.Size = new Size(350, 125);
            panelRevenue.TabIndex = 12;
            panelRevenue.Paint += panelRevenue_Paint_1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(5, 5);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 30);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // labelTotalRevenue
            // 
            labelTotalRevenue.AutoSize = true;
            labelTotalRevenue.Font = new Font("Segoe UI Semibold", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelTotalRevenue.Location = new Point(3, 46);
            labelTotalRevenue.Name = "labelTotalRevenue";
            labelTotalRevenue.Size = new Size(155, 62);
            labelTotalRevenue.TabIndex = 3;
            labelTotalRevenue.Text = "label9";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label5.Location = new Point(39, 2);
            label5.Name = "label5";
            label5.Size = new Size(185, 35);
            label5.TabIndex = 1;
            label5.Text = "Celkové příjmy";
            label5.Click += label5_Click_1;
            // 
            // panelCost
            // 
            panelCost.BorderStyle = BorderStyle.FixedSingle;
            panelCost.Controls.Add(pictureBox1);
            panelCost.Controls.Add(labelTotalCost);
            panelCost.Controls.Add(label6);
            panelCost.Location = new Point(368, 42);
            panelCost.Name = "panelCost";
            panelCost.Size = new Size(350, 125);
            panelCost.TabIndex = 13;
            panelCost.Paint += panelCost_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(5, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 30);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // labelTotalCost
            // 
            labelTotalCost.AutoSize = true;
            labelTotalCost.Font = new Font("Segoe UI Semibold", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelTotalCost.Location = new Point(3, 46);
            labelTotalCost.Name = "labelTotalCost";
            labelTotalCost.Size = new Size(155, 62);
            labelTotalCost.TabIndex = 4;
            labelTotalCost.Text = "label9";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label6.Location = new Point(39, 2);
            label6.Name = "label6";
            label6.Size = new Size(186, 35);
            label6.TabIndex = 2;
            label6.Text = "Celkové výdaje";
            label6.Click += label6_Click;
            // 
            // panelSavings
            // 
            panelSavings.BorderStyle = BorderStyle.FixedSingle;
            panelSavings.Controls.Add(pictureBox2);
            panelSavings.Controls.Add(labelTotalSavings);
            panelSavings.Controls.Add(label7);
            panelSavings.Location = new Point(724, 42);
            panelSavings.Name = "panelSavings";
            panelSavings.Size = new Size(346, 125);
            panelSavings.TabIndex = 14;
            panelSavings.Paint += panelSavings_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(5, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 30);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // labelTotalSavings
            // 
            labelTotalSavings.AutoSize = true;
            labelTotalSavings.Font = new Font("Segoe UI Semibold", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelTotalSavings.Location = new Point(3, 46);
            labelTotalSavings.Name = "labelTotalSavings";
            labelTotalSavings.Size = new Size(155, 62);
            labelTotalSavings.TabIndex = 5;
            labelTotalSavings.Text = "label9";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label7.Location = new Point(39, 2);
            label7.Name = "label7";
            label7.Size = new Size(113, 35);
            label7.TabIndex = 3;
            label7.Text = "Zůstatek";
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "Příjem", "Výdaj" });
            comboBoxType.Location = new Point(216, 6);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(90, 28);
            comboBoxType.TabIndex = 16;
            comboBoxType.Text = "---";
            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            // 
            // comboBoxMonth
            // 
            comboBoxMonth.FormattingEnabled = true;
            comboBoxMonth.Items.AddRange(new object[] { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen", "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" });
            comboBoxMonth.Location = new Point(65, 6);
            comboBoxMonth.Name = "comboBoxMonth";
            comboBoxMonth.Size = new Size(100, 28);
            comboBoxMonth.TabIndex = 17;
            comboBoxMonth.Tag = "";
            comboBoxMonth.Text = "---";
            comboBoxMonth.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(400, 6);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(141, 28);
            comboBoxCategory.TabIndex = 18;
            comboBoxCategory.Text = "---";
            comboBoxCategory.SelectedIndexChanged += comboBoxCatebory_SelectedIndexChanged;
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
            oAplikaciToolStripMenuItem.Size = new Size(182, 26);
            oAplikaciToolStripMenuItem.Text = "O aplikaci";
            oAplikaciToolStripMenuItem.Click += oAplikaciToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { souborToolStripMenuItem, nástrojeToolStripMenuItem, nápovědaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1082, 28);
            menuStrip1.TabIndex = 11;
            menuStrip1.Text = "menuStrip1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(textBoxCostTo);
            panel1.Controls.Add(textBoxCostFrom);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(comboBoxCategory);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(comboBoxType);
            panel1.Controls.Add(comboBoxMonth);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnFilter);
            panel1.Location = new Point(12, 171);
            panel1.Name = "panel1";
            panel1.Size = new Size(1058, 40);
            panel1.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(744, 9);
            label8.Name = "label8";
            label8.Size = new Size(27, 20);
            label8.TabIndex = 22;
            label8.Text = "do";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxCostTo
            // 
            textBoxCostTo.Location = new Point(777, 6);
            textBoxCostTo.Name = "textBoxCostTo";
            textBoxCostTo.Size = new Size(100, 27);
            textBoxCostTo.TabIndex = 21;
            // 
            // textBoxCostFrom
            // 
            textBoxCostFrom.Location = new Point(638, 6);
            textBoxCostFrom.Name = "textBoxCostFrom";
            textBoxCostFrom.Size = new Size(100, 27);
            textBoxCostFrom.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(555, 9);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 19;
            label1.Text = "Částka: od";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelEventDialog
            // 
            labelEventDialog.AutoSize = true;
            labelEventDialog.Font = new Font("Segoe UI", 20F);
            labelEventDialog.Location = new Point(368, 520);
            labelEventDialog.Name = "labelEventDialog";
            labelEventDialog.Size = new Size(109, 46);
            labelEventDialog.TabIndex = 20;
            labelEventDialog.Text = "label1";
            labelEventDialog.Visible = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chart1);
            groupBox1.Location = new Point(769, 217);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(301, 299);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Rozložení výdajů";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 571);
            Controls.Add(groupBox1);
            Controls.Add(labelEventDialog);
            Controls.Add(panel1);
            Controls.Add(panelSavings);
            Controls.Add(panelCost);
            Controls.Add(panelRevenue);
            Controls.Add(labelTotalReports);
            Controls.Add(logTable);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Správa osobních finací";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)logTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            panelRevenue.ResumeLayout(false);
            panelRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panelCost.ResumeLayout(false);
            panelCost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelSavings.ResumeLayout(false);
            panelSavings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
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
        private ComboBox comboBoxCategory;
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
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel panel1;
        private Label labelEventDialog;
        private GroupBox groupBox1;
        private Label label1;
        private Label label8;
        private TextBox textBoxCostTo;
        private TextBox textBoxCostFrom;
        private Label labelTotalRevenue;
        private Label labelTotalCost;
        private Label labelTotalSavings;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}
