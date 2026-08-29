using System;

namespace RepasoFiguras
{
    public abstract class Figura
    {
        private string nombre;

        public Figura(string nombre)
        {
            this.nombre = nombre;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public abstract double CalcularArea(); // cualquier figura hija SI O SI tiene que saber calcular su área

        public override string ToString()
        {
            return $"{nombre} - Área: {CalcularArea():F2}";
        }
    }
}
