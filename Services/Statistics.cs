using System.ComponentModel;

namespace FinanceTracker
{
    // Souhrny spočítané ze zadaného seznamu transakcí
    public class Statistics
    {
        public decimal TotalIncome { get; private set; } //private set: hodnotu jde číst zvenku, ale vyměnit za jiný ho může jen Statistics
        public decimal TotalExpense { get; private set; } //stejný důvod jako u TotalIncome
        public Dictionary<string, decimal> ExpenseByCategory { get; private set; } = new Dictionary<string, decimal>(); //ke každé kategorii string drží součet výdajů decimal (proto slovník)

        public Statistics(BindingList<Transaction> transactions) //spočítá souhrny ze seznamu, který dostane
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

        private void AddExpense(Transaction transaction) //přičte výdaj do celkové částky i do součtu jeho kategorie
        {
            TotalExpense += transaction.Amount;                          //přičti k celkovým výdajům
            if (!ExpenseByCategory.ContainsKey(transaction.Category))    //kategorie ve slovníku ještě není
            {
                ExpenseByCategory.Add(transaction.Category, 0);          //založ ji s nulou
            }
            ExpenseByCategory[transaction.Category] += transaction.Amount;
        }
    }
}