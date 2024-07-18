using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class CashTypeRepository : Repository<CashType>
    {

        public CashTypeRepository(AppDbContext dbContext) : base(dbContext)
        {

        }

        public long GetCashIDByName(string cashType)
        {
            return TableNoTracking.Where(w=>w.CashTypeName == cashType).Select(s=>s.ID).SingleOrDefault();
        }
    }
}
