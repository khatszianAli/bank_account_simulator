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
        
        

        
        

    }
}