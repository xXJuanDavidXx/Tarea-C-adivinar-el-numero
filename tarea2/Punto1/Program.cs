//Usando lógica condicional, crear un juego en el que el usuario adivine un número del 0 a un número máximo.
//1- solicitar al usuario el número máximo
//2-si el. Número del límite máximo no es mayor que cero, que indique que no se puede jugar
//3- calcular un número aleatorio entre el 0 y el número de límite
//4 - pedirle al usuario el número que intenta adivinar
//5- mostrar si el usuario a ganado o si perdió


  
Console.WriteLine("Ingrese el numero maximo: ");
int numMax = Convert.ToInt32(Console.ReadLine());

if (numMax > 0)
{
    Random random = new Random();
    int numRandom = random.Next(0, numMax); //Hacemos el calcilo del numero aleatorio usando el objeto random


    Console.WriteLine("adivina el numero: ");
    int numUser = Convert.ToInt32(Console.ReadLine()); // Le pido el numero a mi victima UwU

    if (numUser == numRandom)
    {
        Console.WriteLine("Ganaste :)");
    }
    else
    {
        Console.WriteLine("Perdiste JAJAJAJAJA");
    }
}

else
{
    Console.WriteLine("No se puede jugar");
}


