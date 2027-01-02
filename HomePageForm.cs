using System.Text.Json;

namespace FinanceTracker
{
    public partial class HomePageForm : Form
    {
        public HomePageForm()
        {
            InitializeComponent();

            logTable.DataBindingComplete += logTable_DataBindingComplete; //šířky sloupců se nastaví, až tabulka dostane data
            HideDropDownMargins();
            this.BackColor = Color.White;

            LoadData();

            FillYears();

            ShowTransactions();
        }

        private const int YearsInFilter = 5;

        private const int HeaderExtraWidth = 5;
        private const int HeaderExtraHeight = 5;
        private const int TypeColumnWeight = 50;
        private const int AmountColumnWeight = 40;
        private const int DateColumnWeight = 40;
        private const int CategoryColumnWeight = 60;

        private void logTable_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e) //upraví vzhled tabulky po vytvoření sloupců
        {
            logTable.RowHeadersWidth = logTable.RowTemplate.Height + HeaderExtraWidth; //záhlaví
            logTable.ColumnHeadersHeight = logTable.RowTemplate.Height + HeaderExtraHeight; 
            logTable.Columns["TypeName"]!.FillWeight = TypeColumnWeight;
            logTable.Columns["Amount"]!.FillWeight = AmountColumnWeight;
            logTable.Columns["Date"]!.FillWeight = DateColumnWeight;
            logTable.Columns["Category"]!.FillWeight = CategoryColumnWeight;
        }

        private void FillYears() //nabídne letošní rok a několik předchozích
        {
            for (int i = 0; i < YearsInFilter; i++)
            {
                comboBoxYear.Items.Add(DateTime.Today.Year - i);
            }
        }

        private void LoadData() //načte data, poškozený soubor nejdřív zazálohuje
        {
            try
            {
                Database.Load();
            }
            catch (JsonException)
            { 
                File.Copy(Database.FileName, Database.FileName + ".bak", true); // poškozený soubor zazálohujeme, ať o data nepřijdeme, true: povolení soubor přepsat
                MessageBox.Show("Soubor s daty je poškozený, byla vytvořena jeho záloha.", "Chyba!");
            }
        }

        private void SaveData(string fileName)
        {
            try //uloží data a případnou chybu zápisu ukáže uživateli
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

        private void HideDropDownMargins() //skryje pruh pro ikony a zaškrtávátka
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items) //pro každou položku horní lišty
            {
                if (item.DropDown is ToolStripDropDownMenu dropDown)
                {
                    dropDown.ShowImageMargin = false; //vypne ikonu
                    dropDown.ShowCheckMargin = false; //vypne zaškrtávání
                }
            }
        }

        private void ShowChart(Statistics statistics) //vykreslí koláčový graf výdajů podle kategorií
        {
            var series = chart1.Series[0];
            series.Points.Clear();
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie; //typ grafu: koláčový

            foreach (var expense in statistics.ExpenseByCategory)
            {
                series.Points.AddXY(expense.Key, expense.Value); //název kategorie a součet ze slovníku
            }
        }

        private decimal ReadAmount(string text, decimal emptyValue) //převede text z částek filtru na číslo
        {
            if (text == "") return emptyValue;
            return Convert.ToDecimal(text);
        }
        
        private void ShowTransactions() //obnoví tabulku, souhrny a graf podle filtrů
        {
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

            int type = comboBoxType.SelectedIndex;

            int year = Database.AllYears; //nevybraný rok znamená všechny roky
            if (comboBoxYear.SelectedIndex >= 0)
            {
                year = Convert.ToInt32(comboBoxYear.Text);
            }

            var tableRows = Database.Filter(year, month, type, category, amountFrom, amountTo); //tabulka ukazuje transakce podle všech filtrů
            logTable.DataSource = tableRows; //zdroj dat pro DataGridView

            ShowSummary(Database.Filter(year, month, type, category, 0, decimal.MaxValue)); //souhrny a graf částku od–do neberou v úvahu

            labelTotalReports.Text = "Celkem záznamů: " + tableRows.Count + " | Uloženo do: " + Database.FileName;
        }



        private void ShowSummary(System.ComponentModel.BindingList<Transaction> transactions) //zapsání dat do karet + graf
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

        private void ukoncitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void resetovatFiltryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            comboBoxMonth.SelectedIndex = -1;
            comboBoxYear.SelectedIndex = -1;
            comboBoxType.SelectedIndex = -1;
            comboBoxCategory.Items.Clear();
            comboBoxMonth.Text = "---";
            comboBoxType.Text = "---";
            comboBoxCategory.Text = "---";
            textBoxCostFrom.Clear();
            textBoxCostTo.Clear();
            ShowTransactions();
        }
        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e) //logika kategorií podle typu transakce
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
            Transaction transaction = new Transaction();

            using (TransactionDialog dialog = new TransactionDialog(transaction)) //dialog dostane odkaz na transakci
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)           //čeká, dokud se okno nezavře
                {
                    Database.Add(transaction);
                    SaveData(Database.FileName);
                    ShowTransactions();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (logTable.CurrentRow == null) return;

            Transaction transaction = (Transaction)logTable.CurrentRow.DataBoundItem!; //null tu nebude: každý řádek tabulky nese transakci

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

            Database.Remove((Transaction)logTable.CurrentRow.DataBoundItem!); //varování o null nevadí ze stejného důvodu jako u úpravy transakce
            SaveData(Database.FileName);
            ShowTransactions();
        }

        private void nováTransakceToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }

        private void exportovatDoJSONToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog()) //systémové okno "uložit jako"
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
