using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinanceTracker
{
    public partial class TransactionDialog : Form
    {
        private Transaction _transaction; //transakce, kterou dialog upravuje, potřebuje ji FillControls i btnSave_Click
        public TransactionDialog(Transaction transaction)
        {
            InitializeComponent();

            this.BackColor = Color.White;

            _transaction = transaction;

            FillControls();
        }

        private void comboBoxType_SelectedIndexChanged(object sender, EventArgs e) //nabídne kategorie podle typu a předvybere první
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
        
        private void btnSave_Click(object sender, EventArgs e) //zkontroluje vstupy a teprve potom je zapíše do transakce
        {
            decimal amount;
            try
            {
                amount = Convert.ToDecimal(textBoxAmount.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Částka musí být číslo.", "Chyba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxType.SelectedIndex < 0 || comboBoxCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Vyberte typ a kategorii.", "Chyba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Database.Validate(amount, comboBoxCategory.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Chyba!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _transaction.Amount = amount;
            _transaction.Type = (TransactionType)comboBoxType.SelectedIndex;
            _transaction.Category = comboBoxCategory.Text;
            _transaction.Date = dateTimePicker.Value.Date;
            _transaction.Note = textBoxNote.Text;
            DialogResult = DialogResult.OK;
        }

        private void FillControls() //předvyplní pole při úpravě existující transakce
        {
            if (_transaction.Category == "") return; //prázdná kategorie znamená novou transakci

            comboBoxType.SelectedIndex = (int)_transaction.Type;
            comboBoxCategory.SelectedItem = _transaction.Category;
            textBoxAmount.Text = _transaction.Amount.ToString();
            dateTimePicker.Value = _transaction.Date;
            textBoxNote.Text = _transaction.Note;
        }
    }
}