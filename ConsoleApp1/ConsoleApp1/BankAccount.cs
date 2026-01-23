namespace ConsoleApp1;

public class BankAccount
{
    public BankAccount(string cvv, string cardNumber)
    {
        this._cvv = cvv;
        this._cardNumber = cardNumber;
    }

    public int GetBalance()
    {
        return _balance;
    }

    public void SetBalance(int balance)
    {
        _balance = balance;
    }
    
    private string _cvv;
    private string _cardNumber;
    private int _balance = 0;
}