using System;
using System.Collections.Generic;

namespace RepasoFiguras
{
    public class Program
    {
        public static void Main()
        {
            List<Figura> figuras = new List<Figura>
            {
                new Circulo(5),
                new Rectangulo(4, 6),
                new Triangulo(3, 8)
            };

            double areaTotal = 0;

            foreach (Figura f in figuras)
            {
                Console.WriteLine(f);
                areaTotal += f.CalcularArea();
            }

            Console.WriteLine($"\nÁrea total de todas las figuras: {areaTotal:F2}");
        }
    }
}
