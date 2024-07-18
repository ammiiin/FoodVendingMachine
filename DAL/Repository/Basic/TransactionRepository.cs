using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class TransactionRepository : Repository<Transaction>
    {
        public TransactionRepository(AppDbContext dbContext) : base(dbContext)
        {

        }
    }
}
