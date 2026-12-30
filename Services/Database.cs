using System.ComponentModel;
using System.Text.Json;

namespace FinanceTracker
{
    //evidence transakcí: filtrování, validace a ukládání do JSON
    public static class Database
    {
        public const int AllMonths = 0;
        public const string AllCategories = "";
        public const int AllTypes = -1;
        public const string FileName = "transactions.json";

        public static BindingList<Transaction> Transactions { get; private set; } = new BindingList<Transaction>();

        //ověří údaje, při chybě vyhodí výjimku s textem pro uživatele
        public static void Validate(decimal amount, string category)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Částka musí být větší než 0.");
            }
            if (category == "")
            {
                throw new ArgumentException("Vyberte kategorii.");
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

        //vrátí transakce vyhovující všem filtrům, od nejnovější
        public static BindingList<Transaction> Filter(int month, int type, string category, decimal amountFrom, decimal amountTo)
        {
            //podmínka platí, když je filtr vypnutý nebo mu záznam odpovídá
            var result = from t in Transactions
                         where (month == AllMonths || t.Date.Month == month)
                            && (type == AllTypes || (int)t.Type == type)
                            && (category == AllCategories || t.Category == category)
                            && t.Amount >= amountFrom && t.Amount <= amountTo
                         orderby t.Date descending
                         select t;

            return new BindingList<Transaction>(result.ToList());
        }

        //uloží všechny transakce do zadaného souboru
        public static void SaveTo(string fileName)
        {
            using (Stream stream = File.Open(fileName, FileMode.Create))
            {
                JsonSerializer.Serialize(stream, Transactions);
            }
        }

        public static void Load()
        {
            //při prvním spuštění soubor ještě neexistuje
            if (!File.Exists(FileName)) return;

            using (Stream stream = File.Open(FileName, FileMode.Open))
            {
                Transactions = JsonSerializer.Deserialize<BindingList<Transaction>>(stream)
                    ?? new BindingList<Transaction>();
            }
        }
    }
}