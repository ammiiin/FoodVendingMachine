using Common.Utilities;
using Entities.Basic;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class CashRegisterRepository : Repository<Entities.Basic.CashRegister>
    {
        public CashRegisterRepository(AppDbContext dbContext) : base(dbContext)
        {

        }

        public List<Entities.Basic.CashRegister> GetCashRegister()
        {
            return Table.Include(i => i.CashRegister_CashType).OrderByDescending(o => o.CashRegister_CashType.CashTypeValue).ToList();
        }

        public List<Entities.Basic.CashRegister> GetCashRegisterNoTrack()
        {
            return TableNoTracking.Include(i => i.CashRegister_CashType).Where(w => w.Count > 0).OrderByDescending(o => o.CashRegister_CashType.CashTypeValue).ToList();
        }

        public bool IncreaseCash(CashRegister cashRegister)
        {
            cashRegister.Count++;
            base.Update(cashRegister);
            return true;
        }


        public bool DecreseCash(CashRegister cashRegister)
        {

            cashRegister.Count--;
            base.Update(cashRegister);
            return true;

        }

    }
}
