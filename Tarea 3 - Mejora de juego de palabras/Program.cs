using System;

class Program
{
    static void Main()
    {
        // Lista de palabras y sus pistas correspondientes
        string[] palabras = { "casa", "perro", "computadora", "carro", "telefono", "wembley", "buenos aires", "taylor swift" };
        string[] pistas = {
            "Es donde vives",
            "Es un animal doméstico",
            "Es una máquina que usas para programar",
            "Lo usas para transportarte",
            "Lo usas para comunicarte",
            "Es un estadio famoso en Londres",
            "Es la capital de Argentina",
            "Es una cantante estadounidense"
        };

        // Seleccionamos una palabra y su pista de forma aleatoria
        Random rnd = new Random();
        int indice = rnd.Next(palabras.Length);

        string palabra = palabras[indice];
        string pista = pistas[indice];

        // Creamos un arreglo de caracteres para mostrar el progreso del jugador
        char[] progreso = new string('*', palabra.Length).ToCharArray();
        int intentos = 5;

        // Iniciamos el juego
        Console.WriteLine("******** Juego de Adivinanza ********");
        Console.WriteLine($"La palabra tiene {palabra.Length} letras.");
        Console.WriteLine("Tienes 5 intentos para adivinarla.");
        Console.WriteLine($"Pista 1: {pista}");

        // Bucle principal del juego
        while (intentos > 0 && new string(progreso).Contains('*'))
        {
            Console.WriteLine("\nPalabra: " + new string(progreso));
            Console.Write("Ingrese una letra: ");
            string entrada = Console.ReadLine();

            // Validamos la entrada del usuario
            if (string.IsNullOrEmpty(entrada) || entrada.Length > 1)
            {
                Console.WriteLine("Debe ingresar solo una letra.");
                continue;
            }

            // Normalizamos la entrada y la palabra a minúsculas
            char letra = char.ToLower(entrada[0]);
            bool acierto = false;

            // Verificamos si la letra está en la palabra
            for (int i = 0; i < palabra.Length; i++)
            {
                // Comparamos en minúsculas pero mantenemos la forma original en el progreso
                if (char.ToLower(palabra[i]) == letra)
                {
                    progreso[i] = palabra[i]; // mantiene la forma original
                    acierto = true;
                }
            }

            // Actualizamos el estado del juego según el resultado del intento
            if (acierto)
            {
                Console.WriteLine($"¡Bien! La letra '{letra}' está en la palabra.");
            }
            // Si el intento es incorrecto, restamos un intento y damos pistas adicionales
            else
            {
                // Restamos un intento y damos pistas adicionales
                intentos--;
                Console.WriteLine($"Fallaste. Te quedan {intentos} vidas.");
                if (intentos == 3) Console.WriteLine("Pista 2: La palabra empieza con '" + palabra[0] + "'");
                if (intentos == 1) Console.WriteLine("Pista 3: La palabra termina con '" + palabra[palabra.Length - 1] + "'");
            }
        }
        // Al finalizar el juego, mostramos el resultado
        if (!new string(progreso).Contains('*'))
        {
            Console.WriteLine("\n ¡Ganaste! La palabra era: " + palabra);
        }
        else
        {
            Console.WriteLine("\n Perdiste. La palabra era: " + palabra);
        }
    }
}
