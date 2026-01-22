namespace ConsoleApp1;

public class Bank
{

    public bool CheckValidCvv(string cvv)
    {
        if(cvv.Length != 3) return false;
        return true;
    }
    public bool CheckValidCardNumber(string cardNumber)
    {
        if(cardNumber.Length != 16 && cardNumber[0] != '4') return false;
        return true;
    }

}