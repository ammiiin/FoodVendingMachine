using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class DeviceRepository : Repository<Device>
    {

        public DeviceRepository(AppDbContext dbContext) : base(dbContext)
        {

        }

        public IQueryable<Device> GetAllItems()
        {
            return TableNoTracking;
        }

        public Device GetItemWithCode(string itemCode)
        {
            return TableNoTracking.Where(w => w.MealCode == itemCode).SingleOrDefault();
        }

        
        public async Task UpdateWithCode(Device device, CancellationToken cancellationToken)
        {
            var meal = Table.Where(w => w.MealCode == device.MealCode).SingleOrDefault();

            meal.MealCount = device.MealCount;
            meal.MealPrice = device.MealPrice;

            await base.UpdateAsync(meal, cancellationToken);
        }

    }
}
