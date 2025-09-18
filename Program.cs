using System.ComponentModel.Design;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace suranyisz
{
    internal class Program
    {
        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(n); i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        static void F1()
        {
            Console.WriteLine("Hello, World!");
        }
        static void F2()
        {
            Console.Write("add meg a neved: ");
            string name = Console.ReadLine();
            Console.WriteLine("szia " + name);
        }
        static void F3()
        {
            Console.Write("adj meg egy számot: ");
            int number = int.Parse(Console.ReadLine());
            Console.WriteLine(number * 2);

        }
        static void F4()
        {
            Console.Write("adj meg egy számot: ");
            int number2 = int.Parse(Console.ReadLine());
            Console.Write("adj meg még egy számot: ");
            int number3 = int.Parse(Console.ReadLine());
            Console.WriteLine("összeadás: " + (number2 + number3));
            Console.WriteLine("kivonás: " + (number2 - number3));
            Console.WriteLine("szorzás: " + (number2 * number3));
            Console.WriteLine("hányados: " + (number2 / number3));
        }
        static void F5()
        {
            Console.Write("adj meg egy számot: ");
            int number4 = int.Parse(Console.ReadLine());
            Console.Write("adj meg még egy számot: ");
            int number5 = int.Parse(Console.ReadLine());
            if (number4 < number5)
            {
                Console.WriteLine(number5);
            }
            else if (number5 < number4)
            {
                Console.WriteLine(number4);
            }
            else
            {
                Console.WriteLine("a számok egyenlőek!!");
            }
        }
        static void F6()
        {
            Console.Write("adj meg egy számot: ");
            int number6 = int.Parse(Console.ReadLine());
            Console.Write("adj meg még egy számot: ");
            int number7 = int.Parse(Console.ReadLine());
            Console.Write("adj meg egy számot: ");
            int number8 = int.Parse(Console.ReadLine());
            if (number6 < number7 && number6 < number8)
            {
                Console.WriteLine("az első szám a legkisebb");
            }
            else if (number7 < number6 && number7 < number8)
            {
                Console.WriteLine("a második szám a legkisebb");
            }
            else
            {
                Console.WriteLine("a harmadik szám a legkisebb");
            }

        }
        static void F7()
        {
            Console.Write("add meg a háromszög első oldalát: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("add meg a háromszög második oldalát: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("add meg a háromszög harmadik oldalát: ");
            int c = int.Parse(Console.ReadLine());
            if (a + b > c && a + c > b && b + c > a)
            {
                Console.WriteLine("szerkezthető");
            }
            else
            {
                Console.WriteLine("nem szerkezhető");
            }

        }
        static void F8()
        {
            Console.Write("adj meg egy számot: ");
            int number9 = int.Parse(Console.ReadLine());
            Console.Write("adj meg még egy számot: ");
            int number10 = int.Parse(Console.ReadLine());

            double szamtani = (number9 + number10) / 2.0;
            double mertani = Math.Sqrt(number9 * number10);

            Console.WriteLine("Számtani közép: " + szamtani);
            Console.WriteLine("Mértani közép: " + mertani);
        }
        static void F9()
        {
            Console.Write("add meg az első együtthatót: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("add meg a második együtthatót: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("add meg a harmadik együtthatót: ");
            int c = int.Parse(Console.ReadLine());

            double masodfoku1 = (-b + Math.Sqrt((b ^ 2 - 4 * a * c)));
            double d = (-b + Math.Sqrt((b ^ 2 - 4 * a * c)));
            if (d > 0)
            {
                Console.WriteLine("az egyenlet megoldható");
            }
            else if (d == 0)
            {
                Console.WriteLine("az egyenletnek egy megoldása van");
            }
            else
            {
                Console.WriteLine("az egyenlet nem megoldható");
            }

        }
        static void F10()
        {
            Console.Write("add meg az első együtthatót: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("add meg a második együtthatót: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("add meg a harmadik együtthatót: ");
            int c = int.Parse(Console.ReadLine());

            double d = Math.Sqrt((b ^ 2 - 4 * a * c));
            if (d > 0)
            {
                Console.WriteLine("az egyenlet megoldható és két megoldása van: x1.: " + ((-b + d) / (2 * a)) + "x2: " + (-b + d));
            }
            else if (d == 0)
            {
                Console.WriteLine("az egyenletnek egy megoldása van x1.: " + ((-b + d) / (2 * a)));
            }
            else
            {
                Console.WriteLine("az egyenlet nem megoldható");
            }
        }
        static void F11()
        {
            Console.Write("Háromszög egyik befogója: ");

            double a = double.Parse(Console.ReadLine());

            Console.Write("Háromszög másik befogója: ");

            double b = double.Parse(Console.ReadLine());

            double a2 = Math.Pow(a, 2);
            double b2 = Math.Pow(b, 2);

            double c2 = a2 + b2;

            double c = Math.Sqrt(c2);

            Console.WriteLine($"Az átfogó hossza {Math.Round(c, 2)}");
        }
        static void F12()
        {
            Console.Write("Téglatest hossza: ");

            double h = double.Parse(Console.ReadLine());

            Console.Write("Téglatest szélessége: ");

            double sz = double.Parse(Console.ReadLine());

            Console.Write("Téglatest magassága: ");

            double m = double.Parse(Console.ReadLine());

            double te = h * m * sz;
            double f = 2 * ((h * m) + (m * sz) + (sz * h));

            Console.WriteLine($"A téglatest felszíne {f}.");
            Console.WriteLine($"A téglatest térfogata {te}.");
        }
        static void F13()
        {
            Console.Write("Kör átmérője: ");

            double d = double.Parse(Console.ReadLine());
            double r = d / 2;

            double r2 = Math.Pow(r, 2);

            double k = r * Math.PI * 2;
            double t = r2 * Math.PI;

            Console.WriteLine($"A kör kerülete: {Math.Round(k, 2)}");
            Console.WriteLine($"A kör területe: {Math.Round(t, 2)}");
        }
        static void F14()
        {
            Console.Write("Körív sugara: ");

            double R = double.Parse(Console.ReadLine());

            Console.Write("Középponti szög: ");

            double fok = double.Parse(Console.ReadLine());

            double cikkT = (fok / 360) * Math.Pow(R, 2) * Math.PI;
            double ivK = (fok / 360) * (2 * R) * Math.PI;

            Console.WriteLine($"A körcikk területe: {Math.Round(cikkT, 2)}");
            Console.WriteLine($"A határoló ív hossza: {Math.Round(ivK, 2)}");
        }
        static void F15()
        {
            Console.Write("adj meg egy számot: ");
            int number9 = int.Parse(Console.ReadLine());

            if (number9 <= 0)
            {
                Console.WriteLine("rossz, pozitív egész számot adj meg");
            }
            else
            {
                for (int i = 1; i <= number9; i++)
                {
                    Console.Write(i);
                    if (i < number9)
                    {
                        Console.Write(" ");
                    }
                }
            }
        }
        static void F16()
        {
            Console.Write("adj meg egy pozitív egész számot: ");
            int number10 = int.Parse(Console.ReadLine());
            int i = 0;
            if (number10 <= 0)
            {
                Console.WriteLine("rossz, pozitív egész számot adj meg");
            }
            else
            {
                while (i != number10)
                {
                    Console.WriteLine(i);
                    i++;
                }
            }
        }
        static void F17()
        {
            Console.Write("adj meg egy pozitív egész számot: ");
            int number11 = int.Parse(Console.ReadLine());

            if (number11 <= 0)
            {
                Console.WriteLine("rossz, pozitív egész számot adj meg");
            }
            else
            {
                Console.WriteLine($"{number11} osztói: ");

                for (int i = 1; i <= number11; i++)
                {
                    if (number11 % i == 0)
                    {
                        Console.Write(i + " ");
                    }
                }
            }
        }
        static void F18()
        {
            Console.Write("adj meg egy pozitív egész számot: ");
            int number12 = int.Parse(Console.ReadLine());

            if (number12 <= 0)
            {
                Console.WriteLine("rossz, pozitív egész számot adj meg");
            }
            else
            {
                int osszeg = 0;

                for (int i = 1; i <= number12; i++)
                {
                    if (number12 % 1 == 0)
                    {
                        osszeg += i;
                    }
                }
                Console.WriteLine($"{number12} osztóinak összege: {osszeg}");
            }
        }
        static void F19()
        {
            Console.Write("adj meg egy pozitív egész számot: ");
            int number13 = int.Parse(Console.ReadLine());

            if (number13 <= 0)
            {
                Console.WriteLine("rossz, pozitív egész számot adj meg");
            }
            else
            {
                int osszeg = 0;

                for (int i = 1; i <= number13; i++)
                {
                    if (number13 % 1 == 0)
                    {
                        osszeg += i;
                    }
                }
                if (osszeg == 2 * number13)
                {
                    Console.WriteLine($"{number13} tökéletes szám");
                }
                else
                {
                    Console.WriteLine($"{number13}nem tökéletes szám");
                }
            }
        }
        static void F20()
        {
            Console.Write("Add meg a hatvány alapját: ");
            int alap = int.Parse(Console.ReadLine());

            Console.Write("Add meg a kitevőt: ");
            int kitevo = int.Parse(Console.ReadLine());

            long eredmeny = 1;

            for (int i = 1; i <= kitevo; i++)
            {
                eredmeny *= alap;
            }

            Console.WriteLine($"{alap}^{kitevo} = {eredmeny}");
        }
        static void F21()
        {
            int number14 = int.Parse(Console.ReadLine());

            if (number14 > 0)
            {
                Console.WriteLine("beolvasva");
            }
            else
            {
                Console.WriteLine("a program csak pozitív számokat olvas be");
            }
        }
        static void F22()
        {
            int sum = 0;

            while (true)
            {
                Console.Write("adj meg egy számot: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int x))
                {
                    Console.WriteLine("nem jó");
                    continue;
                }

                if (x >= 10)
                    break;

                sum += x;
            }

            Console.WriteLine("Összeg: " + sum);
        }
        static void F23()
        {
            Console.Write("adj meg egy számot: ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine("nem jó");
                return;
            }

            int eredeti = n;
            int k = 0;

            while (n % 2 == 0 && n != 0)
            {
                n /= 2;
                k++;
            }

            if (eredeti == 0)
            {
                Console.WriteLine("0 nem bontható ilyen formára");
            }
            else
            {
                Console.WriteLine($"{eredeti} = 2^{k} * {n}");
            }
        }
        static void F24()
        {
            Console.Write("Kérlek adj meg egy szót: ");
            string word = Console.ReadLine();
            while (word != "alma")
            {
                Console.WriteLine("Ez nem az a szó amire gondoltam!");
                Console.Write("Kérlek adj meg egy szót: ");
                word = Console.ReadLine();
            }
            Console.WriteLine("Az alma gyümölcs!");
        }
        static void F25()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            int old = number;
            int i = 0;
            while (number > 3)
            {
                number -= 3;
                i++;
            }
            Console.WriteLine($"{old}={i}*3+{number}");
        }
        static void F26()
        {
            Console.Write("Adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());

            if (IsPrime(number))
            {
                Console.WriteLine($"{number} prímszám.");
            }
            else
            {
                Console.WriteLine($"{number} nem prímszám.");
            }
        }
        static void F24()
        {
            Console.Write("Kérlek adj meg egy szót: ");
            string word = Console.ReadLine();
            while (word != "alma")
            {
                Console.WriteLine("Ez nem az a szó amire gondoltam!");
                Console.Write("Kérlek adj meg egy szót: ");
                word = Console.ReadLine();
            }
            Console.WriteLine("Az alma gyümölcs!");
        }
        static void F25()
        {
            Console.Write("Kérlek adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            int old = number;
            int i = 0;
            while (number > 3)
            {
                number -= 3;
                i++;
            }
            Console.WriteLine($"{old}={i}*3+{number}");
        }
        static void F26()
        {
            Console.Write("Adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());

            if (IsPrime(number))
            {
                Console.WriteLine($"{number} prímszám.");
            }
            else
            {
                Console.WriteLine($"{number} nem prímszám.");
            }
        }
        static void F27()
        {
            Console.Write("Adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            string output = "";
            while (number != 0)
            {
                if (IsPrime(number))
                {
                    output += $"{number} ";
                    number--;
                }
            }
            Console.WriteLine(output);
        }
        static void F28()
        {
            Console.Write("Adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            int old = number;
            string output = "";
            while (number != 0)
            {
                if (IsPrime(number) && old % number == 0)
                {
                    output += $"{number} ";
                    number--;
                }
            }
            Console.WriteLine(output);
        }
        static void F29()
        {
            Console.Write("Adj meg egy számot: ");
            int number = Int32.Parse(Console.ReadLine());
            int old = number;
            string output = "";
            while (number != 0)
            {
                if (IsPrime(number) && old % number == 0)
                {
                    output += $"{number}*";
                    old /= number;
                    number--;
                }
            }
            Console.WriteLine(output);
        }
        static void F30()
        {
            Console.Write("Adj meg az első számot: ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Adj meg a második számot: ");
            int b = Int32.Parse(Console.ReadLine());
            int t = b;
            while (b > 0)
            {
                t = b;
                b = a % b;
                a = t;
            }
            Console.WriteLine($"A szám legnagyobb közös osztója: {a}");
        }
        static void F31()
        {
            Console.Write("Adj meg az első számot: ");
            int a = Int32.Parse(Console.ReadLine());
            Console.Write("Adj meg a második számot: ");
            int b = Int32.Parse(Console.ReadLine());
            int olda = a;
            int oldb = b;
            int t = b;
            while (b > 0)
            {
                t = b;
                b = a % b;
                a = t;
            }
            int lkkt = Math.Abs(olda * oldb) / a;
            Console.WriteLine(lkkt);
        }
        static void Main(string[] args)
        {
        
        }
        
    }
}
