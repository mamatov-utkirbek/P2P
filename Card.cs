namespace BankingSystem;

public class Card
{
    public int Id { get; private set; }
    private static int yangiId = 1;
    public string CardNumber { get; private set; }
    public DateTimeOffset ExpirationDate { get; private set; }
    public string Status { get; private set; }
    public string AccountNumber { get; private set; }


    public Card(string cardNumber, DateTimeOffset expirationDate, string accountNumber)
    {
        Id = yangiId;
        CardNumber = cardNumber;
        ExpirationDate = expirationDate;
        AccountNumber = accountNumber;
        Status = "Active";
        yangiId++;
    }

    public void StatusniOzgartirish(string yangiStatus)
    {
        if (yangiStatus!="Active" && yangiStatus!="Blocked")
        {
            Console.WriteLine("Status togri kelmadi");
            return;
        }
        Status=yangiStatus;
    }
}