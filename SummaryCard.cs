using System.ComponentModel;

namespace FinanceTracker
{
    //karta s jedním souhrnným údajem
    public partial class SummaryCard : UserControl
    {
        public SummaryCard()
        {
            InitializeComponent();
        }

        public void ShowValue(string title, decimal value, Color color)
        {
            labelTitle.Text = title;
            labelValue.Text = value.ToString("N2") + " Kč";
            labelValue.ForeColor = color;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] //ikonu lze nastavit u každé karty zvlášť v designeru
        public Image CardIcon
        {
            get { return pictureBox3.Image!; }
            set { pictureBox3.Image = value; }
        }
    }
}