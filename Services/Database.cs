using System.ComponentModel;
using System.Text.Json;

namespace FinanceTracker
{
    // Evidence transakcí a jejich ukládání do souboru
    public static class Database
    {
        public const int AllMonths = 0;
        public const string AllCategories = "";
        public const int AllTypes = -1;
        public const string FileName = "transactions.json";

        public static BindingList<Transaction> Transactions { get; private set; } = new BindingList<Transaction>();

        static Database()
        {
            Load();
        }

        // Při neplatných údajích vyhodí výjimku s hláškou pro uživatele
        public static void Validate(decimal amount, string category)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Částka musí být větší než 0.");
            }
            if (category == "")
            {
                throw new ArgumentException("Vyber kategorii.");
            }
        }

        public static void Add(Transaction transaction)
        {
            Validate(transaction.Amount, transaction.Category);
            Transactions.Add(transaction);
        }

        public static void Remove(Transaction transaction)
        {
            Transactions.Remove(transaction);
        }

        // Vrátí vybrané transakce seřazené od nejnovější
        public static BindingList<Transaction> Filter(int month, int type, string category, decimal amountFrom, decimal amountTo)
        {
            var result = from t in Transactions
                         where (month == AllMonths || t.Date.Month == month)
                            && (type == AllTypes || (int)t.Type == type)
                            && (category == AllCategories || t.Category == category)
                            && t.Amount >= amountFrom && t.Amount <= amountTo
                         orderby t.Date descending
                         select t;

            return new BindingList<Transaction>(result.ToList());
        }

        public static void Save()
        {
            SaveTo(FileName);
        }

        public static void SaveTo(string fileName)
        {
            using (Stream stream = File.Open(fileName, FileMode.Create))
            {
                JsonSerializer.Serialize(stream, Transactions);
            }
        }

        private static void Load()
        {
            // Při prvním spuštění soubor ještě neexistuje
            if (!File.Exists(FileName)) return;

            using (Stream stream = File.Open(FileName, FileMode.Open))
            {
                Transactions = JsonSerializer.Deserialize<BindingList<Transaction>>(stream)
                    ?? new BindingList<Transaction>();
            }
        }
    }
}