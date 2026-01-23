using System;
using ConsoleApp1;


class Program
{
    static void Main(string[] args)
    {
        Bank myBank = new Bank();
        string userCardNumber;
        string userCvv;
        
        while (true)
        {
            Console.WriteLine("Введите номер карты: ");
            userCardNumber = Console.ReadLine();
            
            if(!myBank.CheckValidCardNumber(userCardNumber)) Console.WriteLine("Не вверный формат карты");
            else
            {
                Console.WriteLine("Введите номер cvv: ");
                userCvv = Console.ReadLine();
                if (!myBank.CheckValidCvv(userCvv))
                {
                    Console.WriteLine("Не вверный формат cvv");
                }
                else break;
            }
        }
        
        BankAccount myBankBakance = new BankAccount(userCvv, userCardNumber);
        
        while (( Console.ReadKey().KeyChar) != 'q')
        {
            Console.WriteLine("Выберите одну из цифр операций: \r\n 1. Посмотреть баланс.\r\n 2. Пополнить счёт \r\n 3. Снять деньги");
            string cmd = Console.ReadLine();

            if (cmd == "1")
            {
                Console.WriteLine(myBankBakance.GetBalance());
            }
            else if (cmd == "2")
            {
                Console.WriteLine("Введите сумму пополненния");
                var balance = myBankBakance.GetBalance();
                var addToBalance = Convert.ToInt32(Console.ReadLine());
                
                while (addToBalance <= 0)
                {
                    Console.WriteLine("Не корректная сумма для пополнения ");
                    addToBalance = Convert.ToInt32(Console.ReadLine());
                }
                    
                
                
                myBankBakance.SetBalance(balance + addToBalance);
            }
            else if (cmd == "3")
            {
                Console.WriteLine("Введите сумму для снятия");
                var balance = myBankBakance.GetBalance();
                var minusToBalance = Convert.ToInt32(Console.ReadLine());
                
                while (minusToBalance <= 0 || balance < minusToBalance)
                {
                    Console.WriteLine("Не корректная сумма для пополнения ");
                    minusToBalance = Convert.ToInt32(Console.ReadLine());
                }
                
                myBankBakance.SetBalance(balance - minusToBalance);
            }
            else
            {
                Console.WriteLine("Не вверный формат команды, пожайлуста введите номер операции которую хотите произвести.");
            }
        }

    }
}