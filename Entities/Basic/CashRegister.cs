using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Basic
{
    public class CashRegister : Base.BaseEntities<long>
    {

        #region Properties

        public CashType CashRegister_CashType { get; set; }

        public byte Count { get; set; }

        #endregion

        #region Configuration

        public class CashRegisterConfiguration : IEntityTypeConfiguration<CashRegister>
        {
            public void Configure(EntityTypeBuilder<CashRegister> builder)
            {
                builder.ToTable("CashRegister", "Basic");
               
            }
        }

        #endregion
    }
}
