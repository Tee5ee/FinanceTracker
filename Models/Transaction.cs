using System.ComponentModel;

namespace FinanceTracker
{
    public enum TransactionType { Income, Expense }

    // Jeden příjem nebo výdaj
    public class Transaction
    {
        [Browsable(false)] // v tabulce se místo něj ukazuje TypeName
        public TransactionType Type { get; set; }

        [DisplayName("Typ")]
        public string TypeName
        {
            get
            {
                if (Type == TransactionType.Income) return "Příjem";
                return "Výdaj";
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