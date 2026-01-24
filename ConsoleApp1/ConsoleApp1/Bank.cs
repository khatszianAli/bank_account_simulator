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
        cardNumber = ReformatCardNumber(cardNumber);
        if(cardNumber.Length != 16 && cardNumber[0] != '4') return false;
        return true;
    }

    public string ReformatCardNumber(string cardNumber)
    {
        string newCardNumber = "";
        foreach (var c in cardNumber)
        {
            if (char.IsDigit(c)) newCardNumber += c;
        }
        return newCardNumber;
    }
}