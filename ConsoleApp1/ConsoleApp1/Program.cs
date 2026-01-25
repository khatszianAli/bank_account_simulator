using System;
using ConsoleApp1;


class Program
{
    static void Main(string[] args)
    {
        Bank myBank = new Bank();
        string userCardNumber;
        string userCvv;
        var checker = (string x)=> x.All(char.IsDigit);
        
        while (true)
        {
            Console.WriteLine("Введите номер карты: ");
            userCardNumber = Console.ReadLine();
            
            while (string.IsNullOrEmpty(userCardNumber) || !checker(userCardNumber) || !myBank.CheckValidCardNumber(userCardNumber) ){ 
                Console.WriteLine("Введите корректный номер карты");
                userCardNumber = Console.ReadLine();
            }
            
            Console.WriteLine("Введите номер cvv: ");
            userCvv = Console.ReadLine();
            if (!myBank.CheckValidCvv(userCvv))
            {
                Console.WriteLine("Не вверный формат cvv");
            }
            else break;
            
        }
        userCardNumber = myBank.ReformatCardNumber(userCardNumber);
        BankAccount myBankBalance = new BankAccount(userCardNumber);

        var attempted = 2;
        while (!myBankBalance.CheckCvv(userCvv) && attempted > 0)
        {
            Console.WriteLine($"Вы ввелли не правильный cvv, у вас осталось {attempted} попыток!\r\nВведите правильный номер cvv: ");
            userCvv = Console.ReadLine();
            attempted--;
        }
        if(attempted == 0 && !myBankBalance.CheckCvv(userCvv))
        {
            Console.WriteLine("Вы потратили все свои попытки!");
            return;
        }
        while (true)
        {
            Console.WriteLine("Выберите одну из цифр операций: \r\n 1. Посмотреть баланс.\r\n 2. Пополнить счёт \r\n 3. Снять деньги \r\n 4. Выйти");
            string cmd = Console.ReadLine();

            if (cmd == "1")
            {
                Console.WriteLine(myBankBalance.GetBalance());
            }
            else if (cmd == "2")
            {
                Console.WriteLine("Введите сумму пополненния");
                var balance = myBankBalance.GetBalance();
                
                var addToBalance = Console.ReadLine();
                

                while (!checker(addToBalance) || addToBalance == "0" || string.IsNullOrEmpty(addToBalance)){
                    Console.WriteLine("Введите корректную сумму пополненния");
                    addToBalance = Console.ReadLine();
                }
                
                myBankBalance.SetBalance(balance + Convert.ToInt64(addToBalance));
            }
            else if (cmd == "3")
            {
                Console.WriteLine("Введите сумму для снятия");
                var balance = myBankBalance.GetBalance();
                var minusToBalance = Console.ReadLine();

                
                while (!checker(minusToBalance) || minusToBalance == "0" || string.IsNullOrEmpty(minusToBalance)){
                    Console.WriteLine("Введите корректную сумму для снятия");
                    minusToBalance = Console.ReadLine();
                }

                if (Convert.ToInt32(minusToBalance) > balance)
                {
                    Console.WriteLine($"Эта сумма больше чем ваш баланс: {balance}. \r\nВведите сумму поменьше или же пополните счет.");
                    continue; 

                }
                
                myBankBalance.SetBalance(balance - Convert.ToInt64(minusToBalance));
            }
            else if (cmd == "4")  break;
            
            else
            {
                Console.WriteLine("Не вверный формат команды, пожайлуста введите номер операции которую хотите произвести.");
                continue;
            }
            Console.WriteLine("Нажмите 'p' для продолжения или 'q' для завершения");
            string cmd2 = Console.ReadLine();
            
            while(cmd2 != "p" && cmd2 != "q")
            {
                Console.WriteLine("Не вверный формат команды. Нажмите 'p' для продолжения или 'q' для завершения");
                 cmd2 = Console.ReadLine();
            }
            if (cmd2 == "q")
            {
                break;
            }
        }
        myBankBalance.SaveData();

    }
}