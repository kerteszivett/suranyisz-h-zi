using System.ComponentModel.Design;
using System.Text;

namespace suranyisz
{
    internal class Program
    {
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

            double d = Math.Sqrt((b ^ 2 - 4 * a * c)));
            if (d > 0)
            {
                Console.WriteLine("az egyenlet megoldható és két megoldása van: x1.: " + ((-b +d)/(2*a)) + "x2: " + (-b + d));
            }
            else if (d == 0)
            {
                Console.WriteLine("az egyenletnek egy megoldása van x1.: " + ((-b +d)/(2*a)));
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

            static void Main(string[] args)
        {

        }
        
    }
}
