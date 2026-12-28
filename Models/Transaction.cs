namespace FinanceTracker
{
    public enum TransactionType { Income, Expense }

    // Jeden příjem nebo výdaj
    public class Transaction
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string Category { get; set; } = "";
        public string Note { get; set; } = "";
    }
}