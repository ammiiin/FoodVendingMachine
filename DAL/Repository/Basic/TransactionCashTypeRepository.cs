using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class TransactionCashTypeRepository : Repository<TransactionCashType>
    {
        public TransactionCashTypeRepository(AppDbContext dbContext) : base(dbContext)
        {

        }
    }
}
