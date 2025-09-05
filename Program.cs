using System.Diagnostics;


BlackList BlackList = new BlackList();
bool IsRunning = true;
while (IsRunning)
{
    Console.WriteLine("1.Get List all Process");
    Console.WriteLine("2.Start process by Name");
    Console.WriteLine("3.Kill process by Id");
    Console.WriteLine("4.Kill processes by Name");
    Console.WriteLine("5.Add Black list");
    Console.WriteLine("6.Remove from Black list");
    Console.WriteLine("7.Exit");
    Console.Write("Chouse: ");
    string chouse = Console.ReadLine();


    switch (chouse)
    {
        case "1":
            Console.Clear();
            writeConsole();
            break;
        case "2":
            Console.Clear();
            startProcessByName();
            break;
        case "3":
            Console.Clear();
            killProcessById();
            break;
        case "4":
            Console.Clear();
            killProcessesByName();
            break;
        case "5":
            Console.Clear();
            BlackList.AddBlackList();
            break;
        case "6":
            Console.Clear();
            BlackList.RemoveFromBlackList();
            break;
        case "7":
            IsRunning = false;
            break;
        default:
            break;
    }
}

void writeConsole()
{
    var processes = Process.GetProcesses();
    foreach (var process in processes)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"Name: ");
        Console.ResetColor();
        Console.Write($"{process.ProcessName}   ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"ID: ");
        Console.ResetColor();
        Console.Write($"{process.Id}   ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"Threads: ");
        Console.ResetColor();
        Console.Write($"{process.Threads.Count}\n");
    }
}

void killProcessById()
{
    Console.Write("Id: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var process = Process.GetProcessById(id);
    process.Kill();
}

void killProcessesByName()
{
    Console.Write("Name: ");
    string name = Console.ReadLine();
    var processes = Process.GetProcessesByName(name);
    foreach (var process in processes)
    {
        process.Kill();
    }
}

void startProcessByName()
{

    Console.Write("Name: ");
    string name = Console.ReadLine();

    if(BlackList.checkProcess(name) !is not null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("This process is in the blacklist");
        Console.ResetColor();
        return;
    }
    else Process.Start(name);
}

