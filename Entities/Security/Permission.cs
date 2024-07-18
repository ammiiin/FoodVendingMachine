using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Security
{
    public class Permission : Base.BaseEntities<long >
    {

        #region Properties

        public long UserID { get; set; }
        public long ActionResourceID { get; set; }

        public User User_Permission { get; set; }
        public ActionResource ActionResource_Permission { get; set; }

        #endregion

        #region Configuration

        public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
        {
            public void Configure(EntityTypeBuilder<Permission> builder)
            {

                builder.ToTable("Permission", "Security");
                builder.HasOne(o => o.User_Permission).WithMany(m => m.Permissions_User).HasForeignKey(f => f.UserID).HasConstraintName("FK_User_Permission");
                builder.HasOne(o => o.ActionResource_Permission).WithMany(m => m.Permissions_ActionResource).HasForeignKey(f => f.ActionResourceID).HasConstraintName("FK_Action_Permission");
                builder.HasIndex(i => new { i.UserID, i.ActionResourceID }).IsUnique().HasDatabaseName("UK_Permission");
            }
        }

        #endregion
    }
}
