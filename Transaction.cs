using System;
using System.Collections.Generic;
using System.Text;

namespace SemestralkaPrvniIterace
{
    internal class Transaction
    {
        public string TransactionType { get; set; }
        public int TransactionAmount { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCategory { get; set; }
        public string TransactionNote { get; set; }

    }
}
