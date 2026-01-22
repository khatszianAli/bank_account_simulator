namespace ConsoleApp1;

public class BankAccount
{
    public BankAccount(string cvv, string cardNumber)
    {
        this._cvv = cvv;
        this._cardNumber = cardNumber;
    }
    
    private string _cvv;
    private string _cardNumber;
}