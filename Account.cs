namespace BankingSystem;

public class Account
{
    public int Id { get; private set; }
    private static int yangiId=1;
    public string AccountNumber { get; private set; }
    public decimal Balance { get;private set; }
    public string  Status {  get; private set; }

    public Account(string accountNumber)
    {
        AccountNumber = accountNumber;
        Balance = 0;
        Status = "Active";
        Id = yangiId;
        yangiId++;
    }

    public void PulQoshish(decimal summa)
    {
        if (Status == "Blocked")
        {
            Console.WriteLine("Xisobdan foydalanish mumkin emas");
            return;
        }
        if (summa > 0)
        {
            Balance += summa;
            Console.WriteLine("Muvafaqoyatli qoshildi");
        }
        else
        {
            Console.WriteLine("Mablag xato");
        }
    }

    public void PulYechish(decimal summa)
    {
        if (Status != "Active")
        {
            Console.WriteLine("Xisobdan foydalanish mumkin emas");
            return;
        }
        if(summa>0 && summa<=Balance)
        {
            Balance -= summa;
            Console.WriteLine("Pul muvafaqiyatli yechildi");
        }
        else
        {
            Console.WriteLine("Mablag yetarli emas");
        }
    }

    public void StatusniOzgartirish(string yangiStatus)
    {
        if (yangiStatus!="Frozen"&&yangiStatus!="Active"&&yangiStatus!="Blocked")
        {
            Console.WriteLine("Status togri kelmadi");
            return;
        }

        Status = yangiStatus;
    }

}