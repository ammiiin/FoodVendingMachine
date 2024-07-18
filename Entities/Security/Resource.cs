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
    public class Resource:Base.BaseEntities<long >
    {

        #region Properties

        [MaxLength(20, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Title { get; set; }

        [MaxLength(30, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Description { get; set; }

        public ICollection<ActionResource> ActionResources_Resource { get; set; }

        #endregion

        #region Configuration

        public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
        {
            public void Configure(EntityTypeBuilder<Resource> builder)
            {
                builder.ToTable("Resource", "Security");
                builder.HasIndex(i => i.Title).IsUnique().HasDatabaseName("UK_Resource_Title");
            }

        }
        #endregion
    }
}
