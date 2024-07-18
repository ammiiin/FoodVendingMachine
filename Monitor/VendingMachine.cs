namespace Monitor
{
    using DAL;
    using DAL.Repository;
    using DAL.Repository.Basic;
    using Entities.Basic;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Diagnostics;

    public class VendingMachine
    {


        AppDbContext context = new AppDbContext();
        public DeviceRepository deviceItems;
        public Money Money { get; }

        public VendingMachine()
        {
            Money = new Money();
            deviceItems = new DeviceRepository(context);
        }

        public decimal MoneyInMachine
        {
            get
            {
                return Money.MoneyInMachine;
            }
        }

        public void DisplayAllItems()
        {
            Console.WriteLine($"\n\n{"#".PadRight(5)} {"Count"} {"Product".PadRight(47)} {"Price".PadLeft(7)}");
            var items = deviceItems.GetAllItems();
            foreach (var item in items)
            {
                if (item.MealCount > 0)
                {

                    string itemNumber = item.MealCode.PadRight(5);
                    string itemsRemaining = item.MealCount.ToString().PadRight(5);
                    string productName = item.MealName.PadRight(40);
                    string price = item.MealPrice.ToString("N0").PadLeft(7);
                    Console.WriteLine($"{itemNumber} {itemsRemaining} {productName} Costs: {price} each");
                }
                else
                {
                    Console.WriteLine($"{item.MealCode}: {item.MealName} IS SOLD OUT.");
                }
            }
        }

        public bool ItemExists(string itemCode)
        {
            if (deviceItems.TableNoTracking.Select(s => s.MealCode).Contains(itemCode))
                return true;
            return false;
        }

        public bool RetreiveItem(string itemCode)
        {
            var items = deviceItems.Table.Where(w => w.MealCode == itemCode).SingleOrDefault();

            if (items.MealCount > 0)
            {

                Device device = new Device()
                {
                    MealCount = items.MealCount--,
                };

                deviceItems.Update(items);
                Money.machineTransaction.AddTransaction(Common.Utilities.TransactionType.Spend, $"Selling Prudoct {items.MealName} With Code {items.MealCode}");

                Money.RemoveMoney(items.MealPrice);
                return true;
            }   
            else
            {
                return false;
            }
        }
    }
}
