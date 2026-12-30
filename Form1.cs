using System.Text.Json;

namespace FinanceTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            HideDropDownMargins();

            this.BackColor = Color.White;

            LoadData();

            ShowTransactions();
        }

        //načte data, poškozený soubor nejdřív zazálohuje
        private void LoadData()
        {
            try
            {
                Database.Load();
            }
            catch (JsonException)
            {
                // poškozený soubor zazálohujeme, ať o data nepřijdeme
                File.Copy(Database.FileName, Database.FileName + ".bak", true);
                MessageBox.Show("Soubor s daty je poškozený, uložil jsem jeho zálohu.", "Chyba!");
            }
        }

        private void SaveData(string fileName)
        {
            try
            {
                Database.SaveTo(fileName);
            }
            catch (IOException)
            {
                MessageBox.Show("Soubor nejde zapsat.", "Chyba!");
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("K souboru nemáte přístup.", "Chyba!");
            }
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
        //vykreslí koláčový graf výdajů podle kategorií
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
        //obnoví tabulku, souhrny a graf podle filtrů
        private void ShowTransactions()
        {
            int month = comboBoxMonth.SelectedIndex + 1; //nevybraný měsíc (-1) dá 0, tedy všechny měsíce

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

        private void btnFilter_Click(object sender, EventArgs e)
        {
            ShowTransactions();
        }

        private void ukončitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Transaction transaction = new Transaction();                  //prázdná transakce

            using (TransactionDialog dialog = new TransactionDialog(transaction)) //dialog dostane odkaz na ni
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)           //čeká, dokud se okno nezavře
                {
                    Database.Add(transaction);                            //dialog ji mezitím vyplnil
                    SaveData(Database.FileName);
                    ShowTransactions();                                   //překresli tabulku, karty a graf
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (logTable.CurrentRow == null) return;

            Transaction transaction = (Transaction)logTable.CurrentRow.DataBoundItem; //varování o null nevadí: CurrentRow je zkontrolovaný a každý řádek tabulky nese transakci

            using (TransactionDialog dialog = new TransactionDialog(transaction))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    SaveData(Database.FileName);
                    ShowTransactions();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (logTable.CurrentRow == null) return;

            if (MessageBox.Show("Opravdu chcete transakci smazat?", "Smazání", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            Database.Remove((Transaction)logTable.CurrentRow.DataBoundItem); //varování o null nevadí ze stejného důvodu jako u úpravy
            SaveData(Database.FileName);
            ShowTransactions();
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
                    SaveData(dialog.FileName);
                }
            }
        }
        
    }
}
