namespace _1PropiedadesNum
{
    public static class Program
    {
        static void Main(string[] args)
        {


            int num;
            do
            {
                Console.WriteLine("Introduce un numero");
            } while (!Int32.TryParse(Console.ReadLine(), out num));
            Console.WriteLine("""
                Eige una de las siguientes opciones:
                1.- Factorial
                2.- Es primo
                3.- Divisores
                4.- Salir
                """);
            bool salir = false;
            while (salir == false)
            {
                switch (Console.ReadLine())
                {

                    case "1":
                        Console.WriteLine("El factorial de {0} es {1}", num, factorial(num));
                        break;
                    case "2":
                        Console.WriteLine(esPrimo(num) ? "Es primo" : "No es primo");
                        break;
                    case "3":
                        Console.Write("Divisores: " + divisores(num));

                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        break;
                }
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }

        }
        public static int factorial(int num)
        {

                checked
                {
                    // Linea añadida para controlar negativos
                    if (num < 0) throw new ArgumentOutOfRangeException(nameof(num), "El número debe ser mayor o igual a 0.");
                    return num <= 1 ? 1 : num * factorial(num - 1);
                }

        }

        public static bool esPrimo(int num)
        {

            bool primo = (num > 1 && num % 2 != 0) || num == 2;
            Console.WriteLine(primo);
            for (int i = 3; i <= Math.Sqrt(num) && primo; i += 2)
                primo = num % i != 0;
            return primo;
        }


        public static string divisores(int num)
        {
            if (num <= 0) throw new ArgumentOutOfRangeException(nameof(num), "El número debe ser mayor que 0.");
            string divisores = "";
            int paso = num % 2 == 0 ? 1 : 2;
            for (int i = 1; i <= num / 2; i += paso)
            {
                if (num % i == 0)
                    divisores += i + ",";
            }
            return divisores + num + "\n";
        }
    }
}
