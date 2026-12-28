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

        private void ShowTransactions()
        {
            logTable.DataSource = Database.Filter(Database.AllMonths, Database.AllCategories);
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

        private void button1_Click(object sender, EventArgs e)
        {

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

        private void comboBoxCatebory_SelectedIndexChanged(object sender, EventArgs e)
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

            if (comboBoxCategory.Items.Count > 0)
            {
                comboBoxCategory.SelectedIndex = 0;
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
    }
}
