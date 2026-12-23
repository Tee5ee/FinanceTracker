using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SemestralkaPrvniIterace
{
    public partial class AddTransactionForm : Form
    {
        public AddTransactionForm()
        {
            InitializeComponent();

            this.BackColor = Color.White;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private static readonly string[] IncomeCategories =
        [
            "Kapesné", "Brigáda", "Investice", "Dary", "Ostatní příjmy"
        ];

        private static readonly string[] ExpenseCategories =
        [
            "Bydlení", "Potraviny", "Jídlo venku", "Doprava", "Zábava",
    "Předplatná", "Oblečení", "Zdraví", "Elektronika", "Ostatní výdaje"
        ];

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxCategory.Items.Clear();

            if (comboBoxType.SelectedItem?.ToString() == "Příjem")
            {
                comboBoxCategory.Items.AddRange(IncomeCategories);
            }
            else
            {
                comboBoxCategory.Items.AddRange(ExpenseCategories);
            }

            if (comboBoxCategory.Items.Count > 0)
            {
                comboBoxCategory.SelectedIndex = 0;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
        }

        
        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
