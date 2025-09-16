//Usando los conceptos de bucle y colección, mejore el juego en una versión 2
//Si el usuario escribe un número erróneo, menor o igual a cero o que no sea entero,la la aplicación se para. #
//Si el usuario se equivoca adivinando, el juego se para y proponer volver a empezar #
//Notas: se debe permitir que el usuario abandone el juego cuándo quiera introduciendo la letra S de salir #,
//
//pedirle al usuario que pida un número máximo de intentos y si escribe números no válidos pedirle volver a escribir. 
//Nivel de dificultad nivel 1= 10 intentos nivel 2= 5 intentos y nivel 3= 3 intentos #
//Al finalizar mostrar el resultado del número que debe adivinar
//
//
List<string> intentos = new List<string>() { "1", "2", "3" };

bool gatillo = true;
int nivel1 = 10;
int nivel2 = 5;
int nivel3 = 3;

Console.WriteLine("Bienvenido al juego de adivina el numero para empezar selecciona un nivel de dificultad");
Console.WriteLine("Nivel 1: 10 intentos");
Console.WriteLine("Nivel 2: 5 intentos");
Console.WriteLine("Nivel 3: 3 intentos");
Console.WriteLine("Seleccione el nivel de dificultad: ");
var nivel = Console.ReadLine();

// Seleciono intentos
if (intentos.Contains(nivel))
{
    int intentosDisponibles = 0;

    if (nivel == "1")
    {
        intentosDisponibles = nivel1;
        Console.WriteLine("Has seleccionado el nivel 1");
    }
    else if (nivel == "2")
    {
        intentosDisponibles = nivel2;
        Console.WriteLine("Has seleccionado el nivel 2");
    }
    else if (nivel == "3")
    {
        intentosDisponibles = nivel3;
        Console.WriteLine("Has seleccionado el nivel 3");
    }

    Console.WriteLine($"Tienes {intentosDisponibles} intentos");

// Pido numero maximo
    int numMax;
    while (true)
    {
        Console.WriteLine("Ingrese el numero maximo para escoger el numero aleatorio (1 a 50), o 's' para salir:");
        var entrada = Console.ReadLine();

        if (entrada.Equals("s", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Saliste del juego.");
            return;
        }

        if (int.TryParse(entrada, out numMax) && numMax > 0 && numMax <= 50)
        {
            break; // valor válido
        }
        else
        {
            Console.WriteLine("Número inválido. Intenta de nuevo...");
        }
    }

    while (gatillo)
    {
        Random random = new Random();
        int numRandom = random.Next(1, numMax + 1);

        Console.WriteLine("Adivina el número o escribe 's' para salir: ");
        var numUser = Console.ReadLine();

        if (numUser.Equals("s", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Mejor no vuelva :v ");
            gatillo = false;
        }
        else if (int.TryParse(numUser, out int numero) && numero == numRandom)
        {
            Console.WriteLine("¡Ganaste! :)");
            gatillo = false;
        }
        else if (int.TryParse(numUser, out numero))
        {
            intentosDisponibles--;
            Console.WriteLine($"Fallaste. Te quedan {intentosDisponibles} intentos");

            if (intentosDisponibles == 0)
            {
                Console.WriteLine($"Se acabaron los intentos. El número era {numRandom}");
                gatillo = false;
            }
            else
            {
                Console.WriteLine("¿Quieres seguir jugando? escribe 'si' para continuar, cualquier otra cosa para salir");
                var respuesta = Console.ReadLine();
                if (!respuesta.Equals("si", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Ni vuelvas por acá :v ");
                    gatillo = false;
                }
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida, intenta con un número o 's' para salir.");
        }
    }
}
else
{
    Console.WriteLine("Nivel inválido. Reinicia el juego.");
}

