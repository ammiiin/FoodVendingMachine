using Common.Exeptions;
using Entities.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DAL.Repository.Basic
{
    public class UserRepository : Repository<User>
    {

        public UserRepository(AppDbContext dbContext) : base(dbContext)
        {

        }

        public Task<User> GetByUserAndPass(string userName, string password, CancellationToken cancellationToken)
        {


            var result = Table
                        .Include(i => i.Permissions_User)
                        .ThenInclude(ti => ti.ActionResource_Permission)
                        .ThenInclude(ti => ti.Resource_ActionResource)
                        .ThenInclude(ti => ti.ActionResources_Resource)
                        .ThenInclude(ti => ti.Action_ActionResource)
                        .Where(w => w.UserName == userName && w.Password == password)
                        .SingleOrDefaultAsync(cancellationToken);   

            return result;
        }

        public async Task AddAsync(User user, string password, CancellationToken cancellationToken)
        {
            var exists = await TableNoTracking.AnyAsync(p => p.UserName == user.UserName);
            if (exists)
                throw new BadRequestException("نام کاربری تکراری است");
            user.Password = password;
            await base.AddAsync(user, cancellationToken);
        }

    }
}
