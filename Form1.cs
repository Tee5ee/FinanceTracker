namespace FinanceTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            HideDropDownMargins();

            this.BackColor = Color.White;

            ShowTransactions();
        }

        private void HideDropDownMargins()
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menutItem && menutItem.DropDown is ToolStripDropDownMenu dropDown)
                {
                    dropDown.ShowImageMargin = false;
                    dropDown.ShowCheckMargin = false;
                }
            }
        }
        private void ShowChart(Statistics statistics)
        {
            var series = chart1.Series[0];
            series.Points.Clear();
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

            foreach (var expense in statistics.ExpenseByCategory)
            {
                series.Points.AddXY(expense.Key, expense.Value);
            }
        }

        // prázdné pole znamená, že se tato hranice nepoužije
        private decimal ReadAmount(string text, decimal emptyValue)
        {
            if (text == "") return emptyValue;
            return Convert.ToDecimal(text);
        }
        private void ShowTransactions()
        {
            // SelectedIndex je -1, když není nic vybráno, takže vyjde 0 = všechny měsíce
            int month = comboBoxMonth.SelectedIndex + 1;

            string category = Database.AllCategories;
            if (comboBoxCategory.SelectedIndex >= 0)
            {
                category = comboBoxCategory.Text;
            }

            decimal amountFrom;
            decimal amountTo;
            try
            {
                amountFrom = ReadAmount(textBoxCostFrom.Text, 0);
                amountTo = ReadAmount(textBoxCostTo.Text, decimal.MaxValue);
            }
            catch (FormatException)
            {
                MessageBox.Show("Částka ve filtru musí být číslo.", "Chyba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // SelectedIndex -1 u typu znamená všechny typy
            int type = comboBoxType.SelectedIndex;

            var tableRows = Database.Filter(month, type, category, amountFrom, amountTo);
            logTable.DataSource = tableRows;

            // souhrny a graf částku od–do neberou v úvahu
            ShowSummary(Database.Filter(month, type, category, 0, decimal.MaxValue));

            labelTotalReports.Text = "Celkem záznamů: " + tableRows.Count + " | Uloženo do: " + Database.FileName;
        }
        private void ShowSummary(System.ComponentModel.BindingList<Transaction> transactions)
        {
            Statistics statistics = new Statistics(transactions);

            cardIncome.ShowValue("Celkové příjmy", statistics.TotalIncome, Color.Green);
            cardExpense.ShowValue("Celkové výdaje", statistics.TotalExpense, Color.Red);
            cardBalance.ShowValue("Zůstatek", statistics.GetBalance(), Color.Black);

            ShowChart(statistics);
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Database.Save();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            ShowTransactions();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void logTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            /* public void editTransaction(*/
        }

        private void panelRevenue_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ukončitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelRevenue_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void souborToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nováTransakceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void uložitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exportovatDoCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nástrojeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void správaKategoriíToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void obnovitDataToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void resetovatFiltryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            comboBoxMonth.SelectedIndex = -1;
            comboBoxType.SelectedIndex = -1;
            comboBoxCategory.Items.Clear();
            comboBoxMonth.Text = "---";
            comboBoxType.Text = "---";
            comboBoxCategory.Text = "---";
            textBoxCostFrom.Clear();
            textBoxCostTo.Clear();
            ShowTransactions();
        }

        private void vymazatVšeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nápovědaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void oAplikaciToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void panelCost_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSavings_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxCategory.Items.Clear();

            if (comboBoxType.SelectedItem?.ToString() == "Příjem")
            {
                comboBoxCategory.Items.AddRange(Categories.Income);
            }
            else
            {
                comboBoxCategory.Items.AddRange(Categories.Expense);
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Transaction transaction = new Transaction();

            using (TransactionDialog dialog = new TransactionDialog(transaction))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Database.Add(transaction);

                    Database.Save();
                    ShowTransactions();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (logTable.CurrentRow == null) return;

            Transaction transaction = (Transaction)logTable.CurrentRow.DataBoundItem;

            using (TransactionDialog dialog = new TransactionDialog(transaction))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Database.Save();
                    ShowTransactions();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (logTable.CurrentRow == null) return;

            Database.Remove((Transaction)logTable.CurrentRow.DataBoundItem);
            Database.Save();
            ShowTransactions();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void nováTransakceToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }

        private void exportovatDoCSVToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "JSON soubor|*.json";
                dialog.FileName = "transakce.json";
                dialog.RestoreDirectory = true;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    Database.SaveTo(dialog.FileName);
                }
            }
        }
        
    }
}
