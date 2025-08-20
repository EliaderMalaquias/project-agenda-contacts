using agenda_contact_project.model;

AgendaSystem agendaSystem = new AgendaSystem();
int optionMenu;

do
{
    Console.WriteLine("=================================");
    Console.WriteLine("          WELCOME USERS          ");
    Console.WriteLine("        CONTACTS BOOK APP        ");
    Console.WriteLine("=================================");
    Console.WriteLine("       [1] - Add Contact         ");
    Console.WriteLine("       [2] - Search Contact      ");
    Console.WriteLine("       [3] - Get All Contact     ");
    Console.WriteLine("       [4] - Delete Contact      ");
    Console.WriteLine("       [5] - Exite               ");
    Console.WriteLine("=================================");
    Console.Write(": ");
    optionMenu = Convert.ToInt16(Console.ReadLine());

    if (optionMenu == 1)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("          WELCOME USERS          ");
        Console.WriteLine("        CONTACTS BOOK APP        ");
        Console.WriteLine("=================================");
        Console.Write("Name: ");
        string? name = Console.ReadLine();
        Console.Write("Number Phone: ");
        string? numberPhone = Console.ReadLine();
        Console.Write("E-mail: ");
        string? email = Console.ReadLine();
        Console.WriteLine("=================================");
        Thread.Sleep(1000);
        Console.Write("Add Contact");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(500);

        agendaSystem.AddContact(new Contact(name!, numberPhone!, email!));
        Console.WriteLine(" ");
        Console.WriteLine("✅Contact Add.");
    }

    if (optionMenu == 2)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("          WELCOME USERS          ");
        Console.WriteLine("        CONTACTS BOOK APP        ");
        Console.WriteLine("=================================");
        Console.Write("Enter Name or Number Phone: ");
        string? nameOrPhone = Console.ReadLine();
        Console.WriteLine("=================================");

        Thread.Sleep(1000);
        Console.Write("Looking For Contact");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(500);

        agendaSystem.GetAllContactByNameOrPhone(nameOrPhone!);
    }

    if (optionMenu == 3)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("          WELCOME USERS          ");
        Console.WriteLine("        CONTACTS BOOK APP        ");
        Console.WriteLine("=================================");

        Thread.Sleep(1000);
        Console.Write("Looking For Contact");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(500);

        agendaSystem.GetContactsAll();
       
    }

    if (optionMenu == 4)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("          WELCOME USERS          ");
        Console.WriteLine("        CONTACTS BOOK APP        ");
        Console.WriteLine("=================================");
        Console.Write("Enter Name or Number Phone: ");
        string? nameOrPhone = Console.ReadLine();
        Console.WriteLine("=================================");

        Thread.Sleep(1000);
        Console.Write("Delete Contact");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.Write(".");
        Thread.Sleep(1000);
        Console.WriteLine(".");
        Thread.Sleep(500);

        agendaSystem.DeleteContactByNameOrPhone(nameOrPhone!);
    }

 

} while (optionMenu != 5);