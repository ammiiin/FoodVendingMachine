using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Basic
{
    public class Device : Base.BaseEntities<long>
    {

        #region Properties

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [MaxLength(100, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string MealName { get; set; }

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [MaxLength(10, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string MealCode { get; set; }

        public byte MealCount { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "Money")]
        public decimal MealPrice { get; set; }

        #endregion

        #region Configuration

        public class DeviceConfiguration : IEntityTypeConfiguration<Device>
        {
            public void Configure(EntityTypeBuilder<Device> builder)
            {
                builder.ToTable("Device", "Basic");

                builder.HasIndex(i => i.MealName).IsUnique().HasDatabaseName("UK_Device_MealName");
                builder.HasIndex(i => i.MealCode).IsUnique().HasDatabaseName("UK_Device_MealCode");
            }
        }

        #endregion
    }
}
