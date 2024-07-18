using DAL;
using DAL.Repository;
using DAL.Repository.Basic;
using Entities.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monitor
{
    public class Menu
    {

        private AppDbContext dbContext = new AppDbContext();
        private DeviceRepository items;
        public Menu()
        {
            items = new DeviceRepository(dbContext);
        }

        public void Desply()
        {

            VendingMachine vm = new VendingMachine();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("WelCome To Amin Food Vending Machine");
                Console.WriteLine("Main Menu");
                vm.DisplayAllItems();
                Console.Write("\nSelect Yore Item:");
                string choice = Console.ReadLine();

                List<CashType> customerCashList = new List<CashType>();
                if (choice != null)
                {

                    if (vm.ItemExists(choice))
                    {
                        var item = items.GetItemWithCode(choice);

                        while (vm.MoneyInMachine < item.MealPrice)
                        {

                            Console.Clear();
                            Console.Write($"Please Insert {(item.MealPrice - vm.MoneyInMachine).ToString("N0")} Toman : ");
                            Console.WriteLine("1,000, 2,000, 5,000, 10,000 , 50,000 , 100,000 Toman");

                            var insert = Console.ReadLine();
                            if (insert == "1000" || insert == "2000" || insert == "5000" || insert == "10000" || insert == "50000" || insert == "100000")
                            {
                                if (vm.Money.AddMoney(insert))
                                {
                                    CashType cashType = new CashType()
                                    {
                                        CashTypeValue = decimal.Parse(insert),
                                        CashTypeName = ((Common.Utilities.CashType)int.Parse(insert)).ToString()
                                    };

                                    customerCashList.Add(cashType);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Insert a valid amount.");
                                Console.ReadLine();
                            }

                        }
                        if ((vm.MoneyInMachine - item.MealPrice) == 0 ? true : vm.Money.CanGiveRestMoney(vm.MoneyInMachine - item.MealPrice))
                        {
                            Console.Clear();
                            vm.RetreiveItem(choice);
                            Console.WriteLine($"\n Enjoy Youre {item.MealName}");
                            Console.ReadLine();
                            string result = vm.MoneyInMachine == 0 ? "0 Toman" : vm.Money.RestMoney(item.MealName);
                            Console.WriteLine("Rest Money: " + result);
                            Console.WriteLine("\n *** Don't Forget to Smile;) ***");
                            vm.Money.AddToCashRegistr(customerCashList , item.MealName);
                        }

                        else
                        {
                            string result = vm.Money.GiveBackMoney(customerCashList);
                            Console.Clear();
                            Console.WriteLine("\nSorry, At this moment, the device does not have your remaining money. Please enter the exact amount");
                            Console.ReadLine();
                            Console.WriteLine("Back Money: " + result);
                            
                        }

                    }
                    else
                    {
                        Console.WriteLine("Please try again");
                    }

                }
                else
                {
                    Console.WriteLine("Please try again");
                }

                Console.ReadLine();
                Console.Clear();
            }
        }

    }
}
