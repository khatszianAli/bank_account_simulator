namespace ConsoleApp1;
using System.Text.Json;

public class BankAccount
{
    public string Cvv { get; set; }
    public string CardNumber {get; set;}
    public int Balance  {get; set;}
    
    public BankAccount() { }
    
    public BankAccount(string cardNumber)
    {
        this.CardNumber = cardNumber;
        this.Cvv = "";
        this.Balance = 0;
    }

    public int GetBalance()
    {
        return Balance;
    }

    public void SetBalance(int balance)
    {
        Balance = balance;
    }

    public void SaveData()
    {
        var bankAccount = new BankAccount
        {
            CardNumber = this.CardNumber,
            Cvv = this.Cvv,
            Balance = this.Balance
        };

        string fileName = $"{CardNumber}.json";
        string json = JsonSerializer.Serialize(bankAccount);

        File.WriteAllText(fileName, json);
    }

    private BankAccount? GetData()
    {
        string fileName = $"{CardNumber}.json";
        
        if (!File.Exists(fileName)) return null;
        
        string jsonString = File.ReadAllText(fileName);
        BankAccount cardData = JsonSerializer.Deserialize<BankAccount>(jsonString)!;
        return cardData;
    }

    public bool CheckCvv(string cvv)
    {
        BankAccount cardData = GetData();
        if (cardData == null)
        {
            Balance = 0;
            Cvv = cvv;
            return true;
        }

        if (Cvv == "")
        {
            this.Cvv = cvv;
        }
        if(cvv != cardData.Cvv)
        {
            return false;
        }
        SetBalance(cardData.Balance);
        return true;
    }
    
 
}