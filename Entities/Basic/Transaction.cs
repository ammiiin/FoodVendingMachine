using Entities.Security;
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
    public class Transaction : Base.BaseEntities<long>
    {

        #region Properties

        public DateTime CreateDateTime { get; set; }

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [StringLength(10, MinimumLength = 10, ErrorMessageResourceName = "StringLength", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string JalaliCreateDateTime { get; set; }

        public long UserID { get; set; }
        public User Transaction_User { get; set; }

        public long TransactionTypeID { get; set; }
        public TransactionType Transaction_TransactionType { get; set; }

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [MaxLength(300, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string Description { get; set; }

        public ICollection<TransactionCashType> Transaction_TransactionCashType { get; set; }

        #endregion

        #region Configuration

        public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
        {
            public void Configure(EntityTypeBuilder<Transaction> builder)
            {
                builder.ToTable("Transaction", "Basic");
                builder.HasOne(o => o.Transaction_User).WithMany(m => m.User_Transaction).HasForeignKey(f => f.UserID).HasConstraintName("FK_Transaction_User");
                builder.HasOne(o => o.Transaction_TransactionType).WithMany(m => m.TransactionType_Transaction).HasForeignKey(f => f.TransactionTypeID).HasConstraintName("FK_Transaction_TransactionType");
            }
        }

        #endregion
    }
}
