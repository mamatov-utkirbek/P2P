namespace BankingSystem;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public  int Role { get; private set; }
    private static int yangiId = 1;

    public  User(string name,int role)
    {
        Id =yangiId;
        Name = name;
        Role = role;
        yangiId++;
    }
}