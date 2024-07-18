using DAL;
using DAL.Repository.Basic;
using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor
{
    public class MachineTransaction
    {

        AppDbContext dbContext = new AppDbContext();
        TransactionRepository transactionRepository;
        TransactionCashTypeRepository transactionCashTypeRepository;
        public MachineTransaction()
        {
            transactionRepository = new TransactionRepository(dbContext);
            transactionCashTypeRepository = new TransactionCashTypeRepository(dbContext);
        }

        public void AddTransaction(List<long> cashTypes, Common.Utilities.TransactionType transactionType, string title)
        {
            List<TransactionCashType> transactions = new List<TransactionCashType>();
            Transaction transaction = new Transaction()
            {
                CreateDateTime = DateTime.Now,
                JalaliCreateDateTime = DateTime.Now.ToPersianDate(),
                TransactionTypeID = (long)transactionType,
                UserID = 1,
                Description = title
            };


            foreach (long cashType in cashTypes)
            {
                TransactionCashType transactionCash = new TransactionCashType()
                {
                    TransactionCashType_Transaction = transaction,
                    CashTypeID = cashType,
                };
                transactions.Add(transactionCash);
            }
            transactionRepository.Add(transaction);
            transactionCashTypeRepository.AddRange(transactions);
        }

        public void AddTransaction(Common.Utilities.TransactionType transactionType, string title)
        {
            Transaction transaction = new Transaction()
            {
                CreateDateTime = DateTime.Now,
                JalaliCreateDateTime = DateTime.Now.ToPersianDate(),
                TransactionTypeID = (long)transactionType,
                UserID = 1,
                Description = title
            };
            transactionRepository.Add(transaction);
        }
    }
}
