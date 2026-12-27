namespace SemestralkaPrvniIterace
{
    public enum TransactionType { Income, Expense }

    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string Category { get; set; } = "";
        public string Note { get; set; } = "";
    }
}