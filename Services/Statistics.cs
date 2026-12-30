using System.ComponentModel;

namespace FinanceTracker
{
    // Souhrny spočítané ze zadaného seznamu transakcí
    public class Statistics
    {
        public decimal TotalIncome { get; private set; }
        public decimal TotalExpense { get; private set; }
        public Dictionary<string, decimal> ExpenseByCategory { get; private set; } = new Dictionary<string, decimal>();

        public Statistics(BindingList<Transaction> transactions)
        {
            foreach (Transaction transaction in transactions)
            {
                if (transaction.Type == TransactionType.Income)
                {
                    TotalIncome += transaction.Amount;
                }
                else
                {
                    AddExpense(transaction);
                }
            }
        }

        public decimal GetBalance()
        {
            return TotalIncome - TotalExpense;
        }

        //přičte výdaj do celkové částky i do součtu jeho kategorie
        private void AddExpense(Transaction transaction)
        {
            TotalExpense += transaction.Amount;

            if (!ExpenseByCategory.ContainsKey(transaction.Category))
            {
                ExpenseByCategory.Add(transaction.Category, 0);
            }
            ExpenseByCategory[transaction.Category] += transaction.Amount;
        }
    }
}