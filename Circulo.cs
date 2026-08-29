using System;

namespace RepasoFiguras
{
    public class Circulo : Figura
    {
        private double radio;

        public Circulo(double radio) : base("Círculo")
        {
            this.radio = radio;
        }

        public double Radio
        {
            get { return radio; }
            set { radio = value; }
        }

        public override double CalcularArea()
        {
            // TODO: completar. Área del círculo = π * radio²
            // Tip: Math.PI ya existe en C#, no hace falta escribir el valor a man
                double AreaCirculo = Math.PI * (radio * radio);
                return AreaCirculo;
                
            
            
        
        }
    }
}
