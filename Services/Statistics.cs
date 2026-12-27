namespace SemestralkaPrvniIterace
{
    public class Statistics
    {
        public decimal TotalIncome { get; }
        public decimal TotalExpense { get; }
        public decimal Balance => TotalIncome - TotalExpense;
        public Dictionary<string, decimal> ExpenseByCategory { get; }

        public Statistics(IEnumerable<Transaction> transactions)
        {
            var list = transactions.ToList();

            TotalIncome = list.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            TotalExpense = list.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            ExpenseByCategory = list
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.Category)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }
    }
}