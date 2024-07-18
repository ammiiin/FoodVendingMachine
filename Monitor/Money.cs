namespace Monitor
{
    using Common.Utilities;
    using DAL;
    using DAL.Repository;
    using DAL.Repository.Basic;
    using Entities.Basic;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Money
    {

        AppDbContext context = new AppDbContext();
        public CashRegisterRepository cashRegisterRepository;
        public CashTypeRepository cashTypeRepository;

        public MachineTransaction machineTransaction { get; set; }

        public Money()
        {
            MoneyInMachine = 0M;
            cashRegisterRepository = new CashRegisterRepository(context);
            cashTypeRepository = new CashTypeRepository(context);
            machineTransaction = new MachineTransaction();
        }



        public decimal MoneyInMachine { get; private set; }

        public bool AddMoney(string amount)
        {
            if (!decimal.TryParse(amount, out decimal amountInserted))
            {
                amountInserted = 0M;
                return false;
            }


            MoneyInMachine += amountInserted;

            return true;
        }

        public bool RemoveMoney(decimal amountToRemove)
        {
            if (this.MoneyInMachine <= 0)
            {
                return false;
            }

            this.MoneyInMachine -= amountToRemove;
            return true;
        }

        public string RestMoney(string mealName)
        {
            string result = string.Empty;


            List<CashRegister> cashRegister = cashRegisterRepository.GetCashRegister().Where(w=>w.Count>0).ToList();
            List<long> iDs = new List<long>();

            for (int i = 0; MoneyInMachine > 0; i++)
            {
                while (cashRegister[i].CashRegister_CashType.CashTypeValue <= MoneyInMachine)
                {
                    if (cashRegister[i].Count > 0)
                    {
                        cashRegisterRepository.DecreseCash(cashRegister[i]);
                        result += $"{(cashRegister[i].CashRegister_CashType.CashTypeValue).ToString("N0")} Toman +";
                        MoneyInMachine = MoneyInMachine - cashRegister[i].CashRegister_CashType.CashTypeValue;
                        iDs.Add(cashRegister[i].CashRegister_CashType.ID);
                    }
                }
            }
            machineTransaction.AddTransaction(iDs, Common.Utilities.TransactionType.Spend, $"Rest Money Of {mealName}");
            return result.Remove(result.Length - 1);
        }

        public bool CanGiveRestMoney(decimal money)
        {
            try
            {
                decimal amount = money;
                List<CashRegister> cashRegister = cashRegisterRepository.GetCashRegisterNoTrack();
                for (int i = 0; amount > 0; i++)
                {
                    while (cashRegister[i].CashRegister_CashType.CashTypeValue <= amount )
                    {
                        if (cashRegister[i].Count > 0)
                        {
                            amount -= cashRegister[i].CashRegister_CashType.CashTypeValue;
                            cashRegister[i].Count--;
                        }
                        else
                        {
                            return false;
                        }

                    }

                }

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public string GiveBackMoney(List<Entities.Basic.CashType> cashes)
        {
            string result = string.Empty;
            for (int i = 0; MoneyInMachine > 0; i++)
            {
                result += $"{(cashes[i].CashTypeValue).ToString("N0")} Toman +";
                MoneyInMachine -= cashes[i].CashTypeValue;
            }

            return result.Remove(result.Length - 1);


        }

        public void AddToCashRegistr(List<Entities.Basic.CashType> customerCashList, string title)
        {
            List<long> iDs = new List<long>();

            foreach (Entities.Basic.CashType cash in customerCashList)
            {
                var cashRegister = cashRegisterRepository.GetCashRegister().Where(w => w.CashRegister_CashType.CashTypeName == cash.CashTypeName).SingleOrDefault();
                cashRegisterRepository.IncreaseCash(cashRegister);
                iDs.Add(cashRegister.CashRegister_CashType.ID);
            }

            machineTransaction.AddTransaction(iDs, Common.Utilities.TransactionType.Income, $"Income Money From Selling {title} ");

        }

    }
}