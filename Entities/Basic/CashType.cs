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
    public class CashType : Base.BaseEntities<long>
    {

        #region Properties

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        [MaxLength(20, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(Common.StringResource.TextResource))]
        public string CashTypeName { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "Money")]
        public decimal CashTypeValue { get; set; }

        public CashRegister CashType_CashRegister { get; set; }
        public ICollection<TransactionCashType> CashType_TransactionCashType { get; set; }

        #endregion

        #region Configuration

        public class CashTypeConfiguration : IEntityTypeConfiguration<CashType>
        {
            public void Configure(EntityTypeBuilder<CashType> builder)
            {
                builder.ToTable("CashType", "Baisc");
                builder.HasIndex(i => i.CashTypeName).IsUnique().HasDatabaseName("UK_CashType_CashTypeName");
                builder.HasIndex(i => i.CashTypeValue).IsUnique().HasDatabaseName("UK_CashType_CashTypeValue");
                builder.HasOne(o => o.CashType_CashRegister).WithOne(o => o.CashRegister_CashType).HasForeignKey<CashRegister>(f => f.ID);
            }
        }


        #endregion

    }
}
