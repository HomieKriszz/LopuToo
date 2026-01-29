using System.Reflection.Metadata.Ecma335;
using System.Threading.Channels;

namespace Loputoo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali mida soovid kasutada!");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Kalkulaator");
            Console.WriteLine("3. Kujund");

            string input = Console.ReadLine();
            Console.Clear();

            switch (input)
            {
                case "1":
                    LoginFailigenereerimine();
                    break;

                case "2":
                    Kalkulaator();
                    break;

                case "3":
                    Kujund();
                    break;

                default:
                    Console.WriteLine("sellist valikut ei ole");
                    break;
            }
        }

        static void LoginFailigenereerimine()
        {
            Console.WriteLine("Sisesta oma nimi");
            string name = Console.ReadLine();


            if (name != "")
            {
                Console.WriteLine("Sinu nimi on " + name);
            }
            else
            {
                Console.WriteLine("Nime ei sisestatud");
            }

            Console.WriteLine("Sisesta oma sünnipäev");
            string Kuupäev = Console.ReadLine();

            if (Kuupäev != "")
            {
                Console.WriteLine("Sinu sünnipäev on " + Kuupäev);
            }
            else
            {
                Console.WriteLine("Sisestaiste vale kuupäeva");
            }

                Console.WriteLine("Salvestab faili läbi konsooli");

            string filePath = "C:/Users/Opilane/Desktop/Nimi_Kuupäev.txt";
            string input = Console.ReadLine();

            File.WriteAllText(filePath, input);
        }

        static void Kujund()
        {
            Console.WriteLine("Sisesta pikkus");
            int row = int.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta laius");
            int width = int.Parse(Console.ReadLine());

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine("");
            }

            int area = row * width;
            int around = 2 * (row + width);

            Console.WriteLine("Pindala on " + area);
            Console.WriteLine("Ümbermõõt on " + around);
        }

        static void Kalkulaator()
        {

            Console.WriteLine("Oled sisenenud kalkulaatorisse");

            Console.WriteLine("Vali tehe: +, -, *, /, #");
            string operation = Console.ReadLine();

            Console.WriteLine("... " + operation + " ...");

            Console.WriteLine("Sisesta esimene number");
            float a = float.Parse(Console.ReadLine());

            Console.WriteLine(a + operation + " ...");

            Console.WriteLine("Sisesta teine number");
            float b = float.Parse(Console.ReadLine());

            Console.WriteLine(a + operation + b);


            switch (operation)
            {
                case "+":
                    Console.WriteLine($"Liitmise tulemus: {a + b}");
                    break;

                case "-":
                    Console.WriteLine($"Lahutamise tulemus: {a - b}");
                    break;

                case "*":
                    Console.WriteLine($"Korrutamise tulemus: {a * b}");
                    break;

                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("Nulliga jagamine ei ole lubatud!");
                    }
                    else
                    {
                        Console.WriteLine($"Jagamise tulemus: {a / b}");
                    }
                    break;

                case "#":
                    {
                        Console.WriteLine("Sisesta kolmas number");

                        float c = float.Parse(Console.ReadLine());
                        float d = b * b - 4 * a * c;

                        Console.WriteLine($"x1 = {(-b + Math.Sqrt(d)) / (2 * a)}, x2 = {(-b + Math.Sqrt(d)) / (2 * a)}");
                    }
                    break;

                default:
                    Console.WriteLine("Tundmatu tehe!");
                    break;

            }
        }
    }
}
