//Implementar una nueva aplicación de consola para el juego "Adivinar número":

//El programa debe elegir un número aleatorio entre 1 y 100.
//El usuario debe intentar adivinar el número.
//Por cada intento, el juego debe indicar si el usuario está "frío", "tibio", "caliente" o "muy caliente" según la cercanía al número objetivo:
//Frío: Diferencia mayor a 30.
//Tibio: Diferencia entre 16 y 30.
//Caliente: Diferencia entre 6 y 15.
//Muy caliente: Diferencia de 5 o menos.
//El juego termina cuando el usuario adivina el número.
using Clase1.Logica;

AdivinarNumero adivinarNumero = new AdivinarNumero();
adivinarNumero.ElegirNumero();

int numeroRandom = adivinarNumero.ObtenerNumero();
int numeroElegido = 0;

//Console.WriteLine("el nuemro es : " + adivinarNumero.ObtenerNumero());
Console.WriteLine("Adivina el numero");

while (numeroElegido != numeroRandom)
{
    Console.Write("ingresa un numero:");
    string p = Console.ReadLine();
    // bool esNumero = int.TryParse(p,out numeroElegido);

    bool esNumero = adivinarNumero.esCaracterValido(p, out numeroElegido);

    if (!esNumero)
    {
        Console.WriteLine("Caracter incorrecto");
    }
    else if (adivinarNumero.esNumeroNoValido(numeroElegido))
    {
        Console.WriteLine("Elige un numero del 1 al 100");
    }
    else
    {
        int diferencia = adivinarNumero.ObtenerDiferencia(numeroRandom, numeroElegido);
        if (diferencia == 0)
        {
            Console.WriteLine("Adivinaste!");
            Console.WriteLine("Juego Terminado");
        }
        else if (diferencia <= 5)
        {
            Console.WriteLine("Muy Caliente");
        }
        else if (diferencia <= 15)
        {
            Console.WriteLine("Caliente");
        }
        else if (diferencia <= 30)
        {
            Console.WriteLine("Tibio");
        }
        else
        {
            Console.WriteLine("Frio");
        }
    }
}

