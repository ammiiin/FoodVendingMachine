using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Utilities
{
    
    public enum CashType
    {
        Hezar = 1000,
        DoHezar = 2000,
        PanjHezar = 5000,
        DahHezar = 10000,
        PanjahHezar = 50000,
        SadHezar = 100000
    }

    public enum TransactionType
    {
        Income = 1,
        Spend
    }
}
