using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Security
{
    public class ActionResource : Base.BaseEntities<long>
    {
        #region Properties

        public long ActionID { get; set; }
        public Action Action_ActionResource { get; set; }

        public long ResourceID { get; set; }
        public Resource Resource_ActionResource { get; set; }

        [MaxLength(30, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string ActionResourceFullName { get; set; }

        public ICollection<Permission> Permissions_ActionResource { get; set; }

        #endregion

        #region Configuration

        public class ActionResourceConfiguration : IEntityTypeConfiguration<ActionResource>
        {
            public void Configure(EntityTypeBuilder<ActionResource> builder)
            {
                builder.ToTable("ActionResource", "Security");
                builder.HasOne(o => o.Action_ActionResource).WithMany(m => m.ActionResources_Action).HasForeignKey(f => f.ActionID).HasConstraintName("FK_ActionResource_Action");
                builder.HasOne(o => o.Resource_ActionResource).WithMany(m => m.ActionResources_Resource).HasForeignKey(f => f.ResourceID).HasConstraintName("FK_ActionResource_Resource");
                builder.HasIndex(i => new { i.ActionID, i.ResourceID }).IsUnique().HasDatabaseName("UK_ActionResource");
            }
        }
        #endregion
    }
}
