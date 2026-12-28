namespace FinanceTracker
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
            cardIncome = new SummaryCard();
            cardExpense = new SummaryCard();
            cardBalance = new SummaryCard();
            ((System.ComponentModel.ISupportInitialize)logTable).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 397);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(122, 22);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Přidat transakci";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(138, 397);
            btnEdit.Margin = new Padding(3, 2, 3, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(82, 22);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Upravit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(226, 397);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 22);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Smazat";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 6);
            label2.Name = "label2";
            label2.Size = new Size(41, 15);
            label2.TabIndex = 4;
            label2.Text = "Měsíc:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(277, 6);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 5;
            label3.Text = "Kategorie:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(153, 6);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 6;
            label4.Text = "Typ:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(776, 3);
            btnFilter.Margin = new Padding(3, 2, 3, 2);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(144, 22);
            btnFilter.TabIndex = 7;
            btnFilter.Text = "Filtrovat";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += button1_Click;
            // 
            // logTable
            // 
            logTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            logTable.Location = new Point(10, 162);
            logTable.Margin = new Padding(3, 2, 3, 2);
            logTable.Name = "logTable";
            logTable.RowHeadersWidth = 51;
            logTable.Size = new Size(657, 225);
            logTable.TabIndex = 8;
            logTable.CellContentClick += logTable_CellContentClick;
            // 
            // labelTotalReports
            // 
            labelTotalReports.AutoSize = true;
            labelTotalReports.Location = new Point(892, 404);
            labelTotalReports.Margin = new Padding(3, 0, 9, 0);
            labelTotalReports.Name = "labelTotalReports";
            labelTotalReports.Size = new Size(38, 15);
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
            chart1.Location = new Point(5, 20);
            chart1.Margin = new Padding(3, 2, 3, 2);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(253, 200);
            chart1.TabIndex = 10;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // comboBoxType
            // 
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "Příjem", "Výdaj" });
            comboBoxType.Location = new Point(189, 3);
            comboBoxType.Margin = new Padding(3, 2, 3, 2);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(79, 23);
            comboBoxType.TabIndex = 16;
            comboBoxType.Text = "---";
            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            // 
            // comboBoxMonth
            // 
            comboBoxMonth.FormattingEnabled = true;
            comboBoxMonth.Items.AddRange(new object[] { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen", "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" });
            comboBoxMonth.Location = new Point(57, 3);
            comboBoxMonth.Margin = new Padding(3, 2, 3, 2);
            comboBoxMonth.Name = "comboBoxMonth";
            comboBoxMonth.Size = new Size(88, 23);
            comboBoxMonth.TabIndex = 17;
            comboBoxMonth.Tag = "";
            comboBoxMonth.Text = "---";
            comboBoxMonth.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(350, 3);
            comboBoxCategory.Margin = new Padding(3, 2, 3, 2);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(124, 23);
            comboBoxCategory.TabIndex = 18;
            comboBoxCategory.Text = "---";
            comboBoxCategory.SelectedIndexChanged += comboBoxCatebory_SelectedIndexChanged;
            // 
            // souborToolStripMenuItem
            // 
            souborToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nováTransakceToolStripMenuItem, uložitToolStripMenuItem, exportovatDoCSVToolStripMenuItem, ukončitToolStripMenuItem });
            souborToolStripMenuItem.Name = "souborToolStripMenuItem";
            souborToolStripMenuItem.Size = new Size(57, 20);
            souborToolStripMenuItem.Text = "Soubor";
            souborToolStripMenuItem.Click += souborToolStripMenuItem_Click;
            // 
            // nováTransakceToolStripMenuItem
            // 
            nováTransakceToolStripMenuItem.Name = "nováTransakceToolStripMenuItem";
            nováTransakceToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            nováTransakceToolStripMenuItem.Size = new Size(211, 22);
            nováTransakceToolStripMenuItem.Text = "Nová transakce";
            nováTransakceToolStripMenuItem.Click += nováTransakceToolStripMenuItem_Click;
            // 
            // uložitToolStripMenuItem
            // 
            uložitToolStripMenuItem.Name = "uložitToolStripMenuItem";
            uložitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            uložitToolStripMenuItem.Size = new Size(211, 22);
            uložitToolStripMenuItem.Text = "Uložit";
            uložitToolStripMenuItem.Click += uložitToolStripMenuItem_Click;
            // 
            // exportovatDoCSVToolStripMenuItem
            // 
            exportovatDoCSVToolStripMenuItem.Name = "exportovatDoCSVToolStripMenuItem";
            exportovatDoCSVToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            exportovatDoCSVToolStripMenuItem.Size = new Size(211, 22);
            exportovatDoCSVToolStripMenuItem.Text = "Exportovat do CSV";
            exportovatDoCSVToolStripMenuItem.Click += exportovatDoCSVToolStripMenuItem_Click;
            // 
            // ukončitToolStripMenuItem
            // 
            ukončitToolStripMenuItem.Name = "ukončitToolStripMenuItem";
            ukončitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            ukončitToolStripMenuItem.Size = new Size(211, 22);
            ukončitToolStripMenuItem.Text = "Ukončit";
            ukončitToolStripMenuItem.Click += ukončitToolStripMenuItem_Click;
            // 
            // nástrojeToolStripMenuItem
            // 
            nástrojeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { správaKategoriíToolStripMenuItem, obnovitDataToolStripMenuItem, resetovatFiltryToolStripMenuItem, vymazatVšeToolStripMenuItem });
            nástrojeToolStripMenuItem.Name = "nástrojeToolStripMenuItem";
            nástrojeToolStripMenuItem.Size = new Size(63, 20);
            nástrojeToolStripMenuItem.Text = "Nástroje";
            nástrojeToolStripMenuItem.Click += nástrojeToolStripMenuItem_Click;
            // 
            // správaKategoriíToolStripMenuItem
            // 
            správaKategoriíToolStripMenuItem.Name = "správaKategoriíToolStripMenuItem";
            správaKategoriíToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.K;
            správaKategoriíToolStripMenuItem.Size = new Size(222, 22);
            správaKategoriíToolStripMenuItem.Text = "Správa kategorií";
            správaKategoriíToolStripMenuItem.Click += správaKategoriíToolStripMenuItem_Click;
            // 
            // obnovitDataToolStripMenuItem
            // 
            obnovitDataToolStripMenuItem.Name = "obnovitDataToolStripMenuItem";
            obnovitDataToolStripMenuItem.ShortcutKeys = Keys.F5;
            obnovitDataToolStripMenuItem.Size = new Size(222, 22);
            obnovitDataToolStripMenuItem.Text = "Obnovit data";
            obnovitDataToolStripMenuItem.Click += obnovitDataToolStripMenuItem_Click;
            // 
            // resetovatFiltryToolStripMenuItem
            // 
            resetovatFiltryToolStripMenuItem.Name = "resetovatFiltryToolStripMenuItem";
            resetovatFiltryToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            resetovatFiltryToolStripMenuItem.Size = new Size(222, 22);
            resetovatFiltryToolStripMenuItem.Text = "Resetovat filtry";
            resetovatFiltryToolStripMenuItem.Click += resetovatFiltryToolStripMenuItem_Click;
            // 
            // vymazatVšeToolStripMenuItem
            // 
            vymazatVšeToolStripMenuItem.Name = "vymazatVšeToolStripMenuItem";
            vymazatVšeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.Delete;
            vymazatVšeToolStripMenuItem.Size = new Size(222, 22);
            vymazatVšeToolStripMenuItem.Text = "Vymazat vše";
            vymazatVšeToolStripMenuItem.Click += vymazatVšeToolStripMenuItem_Click;
            // 
            // nápovědaToolStripMenuItem
            // 
            nápovědaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { oAplikaciToolStripMenuItem });
            nápovědaToolStripMenuItem.Name = "nápovědaToolStripMenuItem";
            nápovědaToolStripMenuItem.Size = new Size(73, 20);
            nápovědaToolStripMenuItem.Text = "Nápověda";
            nápovědaToolStripMenuItem.Click += nápovědaToolStripMenuItem_Click;
            // 
            // oAplikaciToolStripMenuItem
            // 
            oAplikaciToolStripMenuItem.Name = "oAplikaciToolStripMenuItem";
            oAplikaciToolStripMenuItem.ShortcutKeys = Keys.F1;
            oAplikaciToolStripMenuItem.Size = new Size(145, 22);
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
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(947, 24);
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
            panel1.Location = new Point(10, 128);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(926, 30);
            panel1.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(651, 6);
            label8.Name = "label8";
            label8.Size = new Size(21, 15);
            label8.TabIndex = 22;
            label8.Text = "do";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxCostTo
            // 
            textBoxCostTo.Location = new Point(680, 3);
            textBoxCostTo.Margin = new Padding(3, 2, 3, 2);
            textBoxCostTo.Name = "textBoxCostTo";
            textBoxCostTo.Size = new Size(88, 23);
            textBoxCostTo.TabIndex = 21;
            // 
            // textBoxCostFrom
            // 
            textBoxCostFrom.Location = new Point(558, 3);
            textBoxCostFrom.Margin = new Padding(3, 2, 3, 2);
            textBoxCostFrom.Name = "textBoxCostFrom";
            textBoxCostFrom.Size = new Size(88, 23);
            textBoxCostFrom.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(486, 6);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 19;
            label1.Text = "Částka: od";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelEventDialog
            // 
            labelEventDialog.AutoSize = true;
            labelEventDialog.Font = new Font("Segoe UI", 20F);
            labelEventDialog.Location = new Point(322, 390);
            labelEventDialog.Name = "labelEventDialog";
            labelEventDialog.Size = new Size(90, 37);
            labelEventDialog.TabIndex = 20;
            labelEventDialog.Text = "label1";
            labelEventDialog.Visible = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chart1);
            groupBox1.Location = new Point(673, 163);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(263, 224);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Rozložení výdajů";
            // 
            // cardIncome
            // 
            cardIncome.BorderStyle = BorderStyle.FixedSingle;
            cardIncome.CardIcon = (Image)resources.GetObject("cardIncome.CardIcon");
            cardIncome.Location = new Point(10, 32);
            cardIncome.Name = "cardIncome";
            cardIncome.Size = new Size(303, 94);
            cardIncome.TabIndex = 22;
            // 
            // cardExpense
            // 
            cardExpense.BorderStyle = BorderStyle.FixedSingle;
            cardExpense.CardIcon = (Image)resources.GetObject("cardExpense.CardIcon");
            cardExpense.Location = new Point(322, 32);
            cardExpense.Name = "cardExpense";
            cardExpense.Size = new Size(303, 94);
            cardExpense.TabIndex = 23;
            // 
            // cardBalance
            // 
            cardBalance.BorderStyle = BorderStyle.FixedSingle;
            cardBalance.CardIcon = (Image)resources.GetObject("cardBalance.CardIcon");
            cardBalance.Location = new Point(633, 32);
            cardBalance.Name = "cardBalance";
            cardBalance.Size = new Size(303, 94);
            cardBalance.TabIndex = 24;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 428);
            Controls.Add(cardBalance);
            Controls.Add(cardExpense);
            Controls.Add(cardIncome);
            Controls.Add(groupBox1);
            Controls.Add(labelEventDialog);
            Controls.Add(panel1);
            Controls.Add(labelTotalReports);
            Controls.Add(logTable);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Správa osobních finací";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)logTable).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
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
        private Panel panel1;
        private Label labelEventDialog;
        private GroupBox groupBox1;
        private Label label1;
        private Label label8;
        private TextBox textBoxCostTo;
        private TextBox textBoxCostFrom;
        private SummaryCard cardIncome;
        private SummaryCard cardExpense;
        private SummaryCard cardBalance;
    }
}
