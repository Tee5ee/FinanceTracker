namespace FinanceTracker
{
    //statický seznam kategorií společný pro všechny formuláře
    public static class Categories
    {
        public static readonly string[] Income =
            ["Kapesné", "Brigáda", "Investice", "Dary", "Ostatní příjmy"];

        public static readonly string[] Expense =
            ["Bydlení", "Potraviny", "Jídlo venku", "Doprava", "Zábava",
             "Předplatná", "Oblečení", "Zdraví", "Elektronika", "Ostatní výdaje"];
    }
}