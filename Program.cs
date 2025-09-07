namespace startsevalr1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            string game = "Minecraft";
            int number = 8;
            double pi = 3.14;
            char letter = 'S';
            Console.WriteLine($"Ваша любимая игра - {game}");
            Console.WriteLine($"Ваша любимая цифра - {number}");
            Console.WriteLine($"Значение числа пи - {pi}");
            Console.WriteLine($"Ваша любимая буква алфавита - {letter}");
            Console.WriteLine();
            //задание 2
            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power!");
            Console.WriteLine();
            //задание 3
            char kavychki = '"';
            Console.WriteLine($"{kavychki}Hello There{kavychki}");
            Console.WriteLine();
            //задание 4
            Console.WriteLine("Введите стоимость компонентоов компьютера:");
            int monitor = int.Parse(Console.ReadLine());
            int sistem_block = int.Parse(Console.ReadLine());
            int klaviatura = int.Parse(Console.ReadLine());
            int mouse = int.Parse(Console.ReadLine());
            int three_computers = (monitor + sistem_block + klaviatura + mouse) * 3;
            Console.WriteLine(three_computers);
            Console.WriteLine();
            //задание 5
            Console.WriteLine("Введите значения a и b:");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            var result = 3 * (Math.Pow(a + b, 3)) + 275 * (Math.Pow(b, 2)) - 127 * a - 41;
            Console.WriteLine(result);
            Console.WriteLine();
            //задание 6
            Console.Write("Введите свое имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите свое возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Сейчас тебе {age} лет.");
            Console.WriteLine($"В следующем году тебе будет {age + 1}.");
            Console.WriteLine();
            //задание 7
            string name1 = "Polina";
            int age1 = 17;
            string city = "Volgograd";
            Console.WriteLine($"Привет, {name1}! Тебе {age1} лет и ты живёшь в городе {city}.");
            Console.WriteLine();
            //задание 8
            Console.Write("Температура в градусах Цельсия: ");
            int temp_celsia = int.Parse(Console.ReadLine());
            double temp_farengate = 1.8 * temp_celsia + 32;
            Console.WriteLine($"Температура: {temp_farengate}F");
        }
    }
}
