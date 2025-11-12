using System;

namespace Denombrements
{
    class Program
    {
        static void Main(string[] args)
        {
            string choix = "1";
            while (choix != "0")
            {
                Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.Write("Choix :                            ");
                choix = Console.ReadLine();
                if (choix == "0")
                {  
                    Console.ReadLine();
                }
                Console.Write("nombre total d'éléments à gérer = ");
                int n = int.Parse(Console.ReadLine()); 
                if (choix == "1")
                {
                    long r = 1;
                    for (int k = 1; k <= n; k++)
                        r *= k;
                    Console.WriteLine(n + "! = " + r);
                }
                else
                {
                    Console.Write("nombre d'éléments dans le sous ensemble = "); 
                    int t = int.Parse(Console.ReadLine()); 
                    if (choix == "2")
                    {
                        // calcul de r
                        long r = 1;
                        for (int k = (n - t + 1); k <= n; k++)
                            r *= k;
                        //Console.WriteLine("résultat = " + (r1 / r2));
                        Console.WriteLine("A(" + n + "/" + t + ") = " + r);
                    }
                    else
                    {
                        // calcul de r1
                        long r1 = 1;
                        for (int k = (n - t + 1); k <= n; k++)
                            r1 *= k;
                        // calcul de r2
                        long r2 = 1;
                        for (int k = 1; k <= t; k++)
                            r2 *= k;
                        // calcul de r3
                        //Console.WriteLine("résultat = " + (r1 / r2));
                        Console.WriteLine("C(" + n + "/" + t + ") = " + (r1 / r2));
                    }
                }
            }
        }
    }
}
