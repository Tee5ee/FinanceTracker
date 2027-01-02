using System.ComponentModel;

namespace FinanceTracker
{
    public enum TransactionType { Income, Expense } //výčtový typ: transakce je buď příjem (0), nebo výdaj (1)

    //jeden příjem nebo výdaj
    public class Transaction
    {
        [Browsable(false)] //v tabulce se místo něj ukazuje TypeName
        public TransactionType Type { get; set; }

        [DisplayName("Typ")] //nadpis sloupce, který se zobrazí v tabulce
        public string TypeName
        {
            get
            {
                if (Type == TransactionType.Income) return "Příjem";
                else return "Výdaj";
            }
        }

        [DisplayName("Částka (Kč)")]
        public decimal Amount { get; set; }

        [DisplayName("Datum")]
        public DateTime Date { get; set; } = DateTime.Today;

        [DisplayName("Kategorie")]
        public string Category { get; set; } = "";

        [DisplayName("Poznámka")]
        public string Note { get; set; } = "";
    }
}