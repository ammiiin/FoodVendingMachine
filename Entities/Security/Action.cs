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
    public class Action : Base.BaseEntities<long>
    {

        #region Properties

        [MaxLength(20, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Title { get; set; }

        [MaxLength(30, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Description { get; set; }

        public ICollection<ActionResource> ActionResources_Action { get; set; }

        #endregion

        #region Configuration

        public class ActionConfiguration : IEntityTypeConfiguration<Action>
        {
            public void Configure(EntityTypeBuilder<Action> builder)
            {
                builder.ToTable("Action", "Security");
                builder.HasIndex(i => i.Title).IsUnique().HasDatabaseName("UK_Action_Title");
            }


        }
        #endregion
    }
}
