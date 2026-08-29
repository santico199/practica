using System;

namespace RepasoFiguras
{
    public class Triangulo : Figura
    {
        private double baseT;
        private double altura;

        public Triangulo(double baseT, double altura) : base("Triángulo")
        {
            this.baseT = baseT;
            this.altura = altura;
        }

        public double Base
        {
            get { return baseT; }
            set { baseT = value; }
        }

        public double Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        public override double CalcularArea()
        {
            // TODO: completar. Área del triángulo = (base * altura) / 2
            double Calculartri = (baseT * altura) / 2;
            return Calculartri;
        }
    }
}
