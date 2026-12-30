namespace BankingSystem;

public class Account
{
    public int Id { get; private set; }
    private static int yangiId=1;
    public string AccountNumber { get; private set; }
    public decimal Balance { get;private set; }
    public string  Status {  get; private set; }

    public Account(string accountType)
    {
        string prefix = "";
        if (accountType=="Card")
            prefix = "50700";
        else
        {
           prefix = "20200";
        }
        AccountNumber = "";
        Balance = 0;
        Status = "Active";
        Id = yangiId;
        yangiId++;
    }

    public bool PulQoshish(decimal summa)
    {
        if (Status == "Blocked")
        {
            Console.WriteLine("Xisobdan foydalanish mumkin emas");
            return false;
        }
        if (summa > 0)
        {
            Balance += summa;
            Console.WriteLine("Muvafaqoyatli qoshildi");
            return true;
        }
        else
        {
            Console.WriteLine("Mablag xato");
            return false;
        }
    }

    public bool PulYechish(decimal summa)
    {
        if (Status != "Active")
        {
            Console.WriteLine("Xisobdan foydalanish mumkin emas");
            return false;
        }
        if(summa>0 && summa<=Balance)
        {
            Balance -= summa;
            Console.WriteLine("Pul muvafaqiyatli yechildi");
            return true;
        }
        else
        {
            Console.WriteLine("Mablag yetarli emas");
            return false;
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