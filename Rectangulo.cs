using System;

namespace RepasoFiguras
{
    public class Rectangulo : Figura
    {
        private double baseR;
        private double altura;

        public Rectangulo(double baseR, double altura) : base("Rectángulo")
        {
            this.baseR = baseR;
            this.altura = altura;
        }

        public double Base
        {
            get { return baseR; }
            set { baseR = value; }
        }

        public double Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        public override double CalcularArea()
        {
            // TODO: completar. Área del rectángulo = base * altura
            double areaREc = baseR * altura;
            return areaREc;
        }
    }
}
