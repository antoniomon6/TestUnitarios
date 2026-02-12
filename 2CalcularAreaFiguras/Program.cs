using System;
using System.Threading.Channels;

namespace _2CalcularAreaFiguras
{
    public static class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            while (salir == false)
            {
                switch (menu())
                {

                    case 1:
                        Console.Clear();
                        Console.WriteLine("--------Area de un Cuadrado--------");

                        double lado;

                        do Console.Write("Introduce le lado: ");
                        while (!Double.TryParse(Console.ReadLine(), result: out lado) || lado <= 0);

                        Console.WriteLine("El area del cuadrado es: {0}", rectangulo(lado, lado));

                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("--------Area de un Circulo--------");

                        double radio;

                        do Console.Write("Introduce el radio: ");
                        while (!Double.TryParse(Console.ReadLine(), out radio) || radio <= 0);

                        Console.WriteLine("El area del circulo es: {0}", circulo(radio));
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("--------Area de un Rectangulo--------");

                        double baseR, alturaR;

                        do Console.Write("Introduce la base: ");
                        while (!Double.TryParse(Console.ReadLine(), out baseR) || baseR <= 0);

                        do Console.Write("Introduce la altura: ");
                        while (!Double.TryParse(Console.ReadLine(), out alturaR) || alturaR <= 0);
                        Console.WriteLine("El area del rectangulo es: {0}", rectangulo(baseR, alturaR));

                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("--------Area de un Rectangulo--------");

                        double baseT, alturaT;

                        do Console.Write("Introduce la base: ");
                        while (!Double.TryParse(Console.ReadLine(), out baseT) || baseT <= 0);

                        do Console.Write("Introduce la altura: ");
                        while (!Double.TryParse(Console.ReadLine(), out alturaT) || alturaT <= 0);
                        Console.WriteLine("El area del triangulo es: {0}", triangulo(baseT, alturaT));
                        triangulo(baseT, alturaT);

                        break;
                    case 5:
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

        public static int menu()
        {
            int opc;
            Console.WriteLine("""
                Eige una de las siguientes opciones:
                1.- Cuadrado
                2.- Circulo
                3.- Rectangulo
                4.- Triangulo
                5.- Salir
                """);
            do Console.Write("Opcion: ");
            while (!Int32.TryParse(Console.ReadLine(), out opc) || opc < 1 || opc > 5);
            Console.Clear();
            return opc;
        }
        public static double circulo(double radio)
        {
            if (radio <= 0) throw new ArgumentOutOfRangeException(nameof(radio), "El radio debe ser mayor que 0.");
            return radio* radio *Math.PI;

        }
        public static double rectangulo(double base_, double altura)
        {
            if (base_ <= 0) throw new ArgumentOutOfRangeException(nameof(base_), "La base debe ser mayor que 0.");
            if (altura <= 0) throw new ArgumentOutOfRangeException(nameof(altura), "La altura debe ser mayor que 0.");
            return base_ * altura;
        }
        public static double triangulo(double base_, double altura)
        {
            if (base_ <= 0) throw new ArgumentOutOfRangeException(nameof(base_), "La base debe ser mayor que 0.");
            if (altura <= 0) throw new ArgumentOutOfRangeException(nameof(altura), "La altura debe ser mayor que 0.");
            return (base_ * altura) / 2;
        }
    }
}
