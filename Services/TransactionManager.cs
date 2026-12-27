namespace SemestralkaPrvniIterace
{
    public class TransactionManager
    {
        private readonly List<Transaction> _transactions = new();

        public IReadOnlyList<Transaction> Transactions => _transactions;

        public void Add(Transaction t)
        {
            Validate(t);
            _transactions.Add(t);
        }

        public void Update(Transaction t)
        {
            Validate(t);
            int index = _transactions.FindIndex(x => x.Id == t.Id);
            if (index < 0)
                throw new ArgumentException("Transakce nebyla nalezena.");
            _transactions[index] = t;
        }

        public void Remove(Guid id) => _transactions.RemoveAll(x => x.Id == id);

        // null znamená "nefiltrovat"
        public List<Transaction> Filter(int? year = null, int? month = null, string? category = null)
        {
            return _transactions
                .Where(t => year == null || t.Date.Year == year)
                .Where(t => month == null || t.Date.Month == month)
                .Where(t => category == null || t.Category == category)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        private static void Validate(Transaction t)
        {
            if (t.Amount <= 0)
                throw new ArgumentException("Částka musí být větší než 0.");

            if (t.Date.Date > DateTime.Today)
                throw new ArgumentException("Datum nesmí být v budoucnosti.");

            var allowed = t.Type == TransactionType.Income ? Categories.Income : Categories.Expense;
            if (!allowed.Contains(t.Category))
                throw new ArgumentException("Vyber platnou kategorii.");

            if (t.Note.Length > 200)
                throw new ArgumentException("Poznámka může mít nejvýše 200 znaků.");
        }
    }
}