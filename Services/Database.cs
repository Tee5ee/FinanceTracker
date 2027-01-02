using System.ComponentModel;
using System.Text.Json;

namespace FinanceTracker
{
    //evidence transakcí: filtrování, validace a ukládání do JSON
    public static class Database
    {
        public const int AllMonths = 0;
        public const int AllYears = 0;
        public const string AllCategories = "";
        public const int AllTypes = -1;
        public const string FileName = "transactions.json";

        public static BindingList<Transaction> Transactions { get; private set; } = new BindingList<Transaction>(); //private set: seznam jde číst zvenku, ale vyměnit za jiný ho může jen Database                                                                                                     //BindingList abychom věděli, že se změnil a díky tomu se automaticky vykreslí nový DataGridView

        public static void Validate(decimal amount, string category) //ověří údaje, při chybě vyhodí výjimku s textem pro uživatele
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

        public static BindingList<Transaction> Filter(int month, int type, string category, decimal amountFrom, decimal amountTo) //vrátí transakce vyhovující všem filtrům, od nejnovější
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

        public static BindingList<Transaction> Filter(int year, int month, int type, string category, decimal amountFrom, decimal amountTo) //vrátí transakce vyhovující všem filtrům, od nejnovější
        {
            var result = from t in Transactions 
                         where (year == AllYears || t.Date.Year == year)                //projdi všechny transakce, každou nazvi t
                            && (month == AllMonths || t.Date.Month == month)            //filtr vypnutý, nebo sedí měsíc
                            && (type == AllTypes || (int)t.Type == type)                //(int) převede enum na číslo 0 nebo 1
                            && (category == AllCategories || t.Category == category)
                            && t.Amount >= amountFrom && t.Amount <= amountTo           //částka je v rozsahu
                         orderby t.Date descending                                      //od nejnovější
                         select t;                                                      //vyber celou transakci

            return new BindingList<Transaction>(result.ToList());//seznam, který umí zobrazit tabulka
        }

        public static void SaveTo(string fileName) //uloží všechny transakce do zadaného souboru
        {
            using (Stream stream = File.Open(fileName, FileMode.Create))  //vytvoř nebo přepiš, using soubor sám zavře
            {
                JsonSerializer.Serialize(stream, Transactions);           //objekty -> text JSON
            }
        }

        public static void Load()
        {
            //při prvním spuštění soubor ještě neexistuje
            if (!File.Exists(FileName)) return;

            using (Stream stream = File.Open(FileName, FileMode.Open))
            {
                Transactions = JsonSerializer.Deserialize<BindingList<Transaction>>(stream) ?? new BindingList<Transaction>(); //JSON -> objekty
            }
        }
    }
}