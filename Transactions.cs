namespace BankingSystem;

public class Transactions
{
    public int Id { get; private set; }
    private static int yangiId = 1;
    public string SenderAccount { get; private set; }
    public string ReceiverAccount { get; private set; }
    public decimal Amount { get; private set; }
    public string Status { get; private set; }
    public DateTimeOffset DateIn { get; private set; }
    public string PaymentType { get; private set; }
    

    public Transactions(string senderAccount, string receiverAccount, decimal amount, string status, string paymentType = "P2P")
    {
        
        Id = yangiId;
        SenderAccount = senderAccount;
        ReceiverAccount = receiverAccount;
        Amount = amount;
        Status = status;
        DateIn = DateTimeOffset.Now;
        yangiId++;
        PaymentType = paymentType;
    }
}