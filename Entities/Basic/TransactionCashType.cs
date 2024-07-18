using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Basic
{
    public class TransactionCashType : Base.BaseEntities<long>
    {
        #region Properties

        public long CashTypeID { get; set; }
        public CashType TransactionCashType_CashType { get; set; }

        public long TransactionID { get; set; }
        public Transaction TransactionCashType_Transaction { get; set; }

        #endregion

        #region Configuration

        public class TransactionCashTypeConfiguration : IEntityTypeConfiguration<TransactionCashType>
        {
            public void Configure(EntityTypeBuilder<TransactionCashType> builder)
            {

                builder.ToTable("TransactionCashType", "Basic");
                builder.HasOne(o => o.TransactionCashType_Transaction).WithMany(m => m.Transaction_TransactionCashType).HasForeignKey(f => f.TransactionID).HasConstraintName("FK_TransactionCashType_Transaction");
                builder.HasOne(o => o.TransactionCashType_CashType).WithMany(m => m.CashType_TransactionCashType).HasForeignKey(f => f.CashTypeID).HasConstraintName("FK_TransactionCashType_CashType");

            }
        }

        #endregion


    }
}
