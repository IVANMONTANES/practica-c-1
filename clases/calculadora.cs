namespace EspacioCalculadora
{
    public class Calculadora
    {
        private double Dato;

        public double dato {get => Dato;}

        // metodos //
        public void Sumar(double numero)
        {
            Dato += numero;
        }

        public void Restar(double numero)
        {
            Dato -= numero;
        }

        public void Multiplicar(double numero)
        {
            Dato *= numero;
        }

        public void Dividir(double numero)
        {
            if(numero == 0)
            {
                Console.WriteLine("la division entre 0 no esta permitida");
            }
            else
            {
                Dato /= numero;
            }
        }

        public void Limpiar()
        {
            Dato = 0;
        }

    }
}