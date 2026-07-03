using System;

class Videojuego
{
    static void Main()
    {
        int saludPersonaje = 100;
        int pocionesDisponibles = 3;

        Console.WriteLine($"--- Estado Inicial ---");
        Console.WriteLine($"Salud: {saludPersonaje} | Pociones: {pocionesDisponibles}\n");

        // 1. Paso por Valor.
        RecibirDano(saludPersonaje, 30);
        Console.WriteLine($"Después de RecibirDano (Por Valor): Salud = {saludPersonaje} (No cambió en Main)");

        // 2. Paso por Referencia (ref): Modificamos directamente las variables del Main
        UsarPocionSancion(ref saludPersonaje, ref pocionesDisponibles);

        Console.WriteLine($"\n--- Estado Final (Luego de la Poción) ---");
        Console.WriteLine($"Salud: {saludPersonaje} | Pociones: {pocionesDisponibles}");
    }

    // PASO POR VALOR
    static void RecibirDano(int salud, int dano)
    {
        salud -= dano;
        Console.WriteLine($"[Log En Funcion] El personaje recibió daño. Salud interna: {salud}");
    }

    // PASO POR REFERENCIA
    static void UsarPocionSancion(ref int salud, ref int pociones)
    {
        if (pociones > 0)
        {
            salud += 50;     // Modifica directamente el saludPersonaje de Main
            pociones -= 1;   // Modifica directamente el pocionesDisponibles de Main
            Console.WriteLine($"\n[Log En Funcion] ¡Poción utilizada con éxito!");
        }
    }
}
