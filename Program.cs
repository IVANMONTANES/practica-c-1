using System.Text;
using EspacioCalculadora;
Calculadora calculadora = new Calculadora();
int decision;
string decisionString;
bool seguir = true;
do
{   
    Console.WriteLine("========== CALCULADORA ==========");
    Console.WriteLine("Valor Actual = "+calculadora.dato);
    Console.WriteLine("1: Sumar");
    Console.WriteLine("2: Restar");
    Console.WriteLine("3: Multiplicar");
    Console.WriteLine("4: Dividir");
    Console.WriteLine("5: Limpiar");
    Console.WriteLine("6: Salir");
    Console.WriteLine("ingrese una opcion:");
    decisionString = Console.ReadLine();
    bool conversionResultado = int.TryParse(decisionString, out decision);
    if (conversionResultado)
    {
        if(decision >= 1 && decision <= 4)
        {
            double numero;
            string numeroString;
            Console.WriteLine("ingrese un numero:");
            numeroString = Console.ReadLine();
            bool conversionNumero = double.TryParse(numeroString, out numero);
            if (conversionNumero)
            {
                switch (decision)
                {
                    case 1: calculadora.Sumar(numero); break;
                    case 2: calculadora.Restar(numero); break;
                    case 3: calculadora.Multiplicar(numero); break;
                    case 4: calculadora.Dividir(numero); break;
                }
            }
            else
            {
                Console.WriteLine("Porfavor Ingrese Un Numero");
            }
        }else if(decision == 5)
        {
            calculadora.Limpiar();
        }else if(decision == 6)
        {
            seguir = false;
        }
        else
        {
            Console.WriteLine("Se Ingreso Una Opcion No Valida");
        }
    }
    else
    {
        Console.WriteLine("Porfavor Ingrese Un Numero");
    }
        
}while(seguir);

