using System.Diagnostics;

public class BlackList
{
    List<string> Blacklist = new List<string>();
    
    public void AddBlackList()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Blacklist.Add(name);
    }
    public void RemoveFromBlackList()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Blacklist.Remove(name);
    }
    
    public string checkProcess(string name)
    {
        foreach (var item in Blacklist)
        {
            if (item == name)
            {
                return item;
            }
        }
        return null;
    }
};
