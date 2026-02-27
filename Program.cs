namespace panzio;

class Program
{
    public static int[] SzobakFoglalt = new int[12];

    static void Erkezes()
    {
        Console.WriteLine("Mennyi vendég jött?");
        int bejovo = Convert.ToInt32(Console.ReadLine());
        int index = 0;
        while (bejovo != 0)
        {
            if (SzobakFoglalt[index] == 0)
            {
                if (bejovo % 2 == 0)
                {
                    SzobakFoglalt[index] = 2;
                    bejovo -= 2;
                }
                else
                {
                    SzobakFoglalt[index] = 1;
                    bejovo--;
                }
            }
            index++;
        }
        Console.WriteLine("Adatok rögzitve.\nVissza a menüpontba.");
        Console.ReadKey();
        Console.Clear();
        
    }
    
    static void Listazas()
    {
        int szoba = 1;
        Console.WriteLine("\n A foglalt szobák(vendégszámal): ");
        foreach (int szob in SzobakFoglalt)
        {
            
            if (szob != 0)
            {
                Console.WriteLine($"Szobaszám:{szoba}, vendégek száma a szobában:{szob}");
            }

            szoba++;
        }
        Console.WriteLine();
        Console.WriteLine("Feladat elvégezve.\nVissza a menüpontba.");
        Console.ReadKey();
        Console.Clear();
    }

    static void Torles()
    {
        Console.WriteLine("Melyik szobához való foglalást szeretné törölni?(nyomjon egy üres Entert a kilépéshez.)");
        string torlendo;
        do
        {
            torlendo = Console.ReadLine();
            if (torlendo != "")
            {
                int atvalt = Convert.ToInt32(torlendo); 
                if (SzobakFoglalt[atvalt] == 0)
                {
                    Console.WriteLine("Ebben a szobában amúgy sincsenek.\nVálasz másikat.");
                    
                }
                else
                {
                    SzobakFoglalt[atvalt] = 0;
                    Console.WriteLine("Törölve.. Akkar még valamit törölni?");
                }
            }
                
            
        } while (torlendo != "");

        Console.WriteLine("Vissza a menüpontba.");
        Console.ReadKey();
        Console.Clear();
    }

    static void Osszes()
    {
        int szum = 0;
        foreach (int szob in SzobakFoglalt)
        {
            if (szob != 0)
            {
                szum += szob;
            }
        }

        Console.WriteLine($"Az össz vendégek száma: {szum}");
        Console.ReadKey();
        Console.Clear();
    }

    static void Profit()
    {
        int osszeg = 0;
        foreach (int ember in SzobakFoglalt)
        {
            switch (ember)
            {
                case 1:
                    osszeg += 24000;
                    break;
                case 2:
                    osszeg += 36000;
                    break;
            }
        }

        Console.WriteLine($"Ennyi bevételre teszünk szert szilveszter alkalmával: {osszeg}FT.");
        Console.ReadKey();
        Console.Clear();
    }

    static void Bukas()
    {
        int vesszteseg = 0;
        foreach (int szob in SzobakFoglalt)
        {
            switch (szob)
            {
                case 0:
                    vesszteseg += 36000;
                    break;
                case 1:
                    vesszteseg += 12000;
                    break;
                
            }
        }

        if (vesszteseg != 0)
        {
        Console.WriteLine($"Teltházhoz képest ennyit bukunk: {vesszteseg}FT.");
        }
        else
        {
            Console.WriteLine("Teltház van.. Nem bukunk semmit");
        }
        Console.ReadKey();
        Console.Clear();
    }
    
    static void Main(string[] args)
    {
        char valasz;
        do
        {
            Console.WriteLine("|--------------------------------------------------------|");
            Console.WriteLine("Menu: \n\t1. Foglalás: \n\t2. Foglalások listázása \n\t3. Foglalás törlése \n\t4. Vendégek száma \n\t5. Bevétel \n\t6. Mennyi bukko \n\t7. Kilépés");
            valasz = Console.ReadLine()[0];
            switch (valasz)
            {
                case '1':
                    Erkezes();
                    break;
                case '2':
                    Listazas();
                    break;
                case '3':
                    Torles();
                    break;
                case '4':
                    Osszes();
                    break;
                case '5':
                    Profit();
                    break;
                case '6':
                    Bukas();
                    break;
                case'7':
                    Console.WriteLine("Viszlát!");
                    break;
            }
        } while (valasz != '7');
    }
}