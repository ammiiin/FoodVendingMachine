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
    public class TransactionType : Base.BaseEntities<long>
    {

        #region Properties 

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [MaxLength(40, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Title { get; set; }

        public ICollection<Transaction> TransactionType_Transaction { get; set; }

        #endregion

        #region Configuration

        public class TransactionTypeConfiguration : IEntityTypeConfiguration<TransactionType>
        {
            public void Configure(EntityTypeBuilder<TransactionType> builder)
            {
                builder.ToTable("TransactionType", "Basic");
                builder.HasIndex(i => i.Title).IsUnique().HasDatabaseName("UK_TransactionType_Title");
            }
        }

        #endregion
    }
}
