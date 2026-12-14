using System;

class Program
{
    static void Main()
    {
        string[] nombres = CapturarNombres();
        double[] calificaciones = CapturarCalificaciones(nombres.Length);
        double[] ordenadas = (double[])calificaciones.Clone();
        string[] nombresOrdenados = (string[])nombres.Clone();

        Console.Write("Orden (1=menor a mayor, 2=mayor a menor): ");
        int opcion = LeerEntero(1, 2);
        long comparaciones = 0, intercambios = 0;

        for (int i = 0; i < ordenadas.Length - 1; i++)
            for (int j = 0; j < ordenadas.Length - 1 - i; j++)
            {
                comparaciones++;
                bool cambiar = opcion == 1 ? ordenadas[j] > ordenadas[j + 1] : ordenadas[j] < ordenadas[j + 1];
                if (cambiar)
                {
                    (ordenadas[j], ordenadas[j + 1]) = (ordenadas[j + 1], ordenadas[j]);
                    (nombresOrdenados[j], nombresOrdenados[j + 1]) = (nombresOrdenados[j + 1], nombresOrdenados[j]);
                    intercambios++;
                }
            }

        Console.WriteLine("\nLISTA ORIGINAL"); Mostrar(nombres, calificaciones);
        Console.WriteLine("\nLISTA ORDENADA"); Mostrar(nombresOrdenados, ordenadas);
        Console.WriteLine($"Comparaciones: {comparaciones} | Intercambios: {intercambios}");
    }

    static string[] CapturarNombres()
    {
        Console.Write("Cantidad de estudiantes: ");
        int n = LeerEntero(1, 100);
        string[] nombres = new string[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre {i + 1}: ");
            nombres[i] = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombres[i]))
            { Console.Write("Escribe un nombre válido: "); nombres[i] = Console.ReadLine() ?? ""; }
        }
        return nombres;
    }

    static double[] CapturarCalificaciones(int n)
    {
        double[] datos = new double[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Calificación de estudiante {i + 1} (0 a 100): ");
            while (!double.TryParse(Console.ReadLine(), out datos[i]) || datos[i] < 0 || datos[i] > 100)
                Console.Write("Dato inválido. Ingresa de 0 a 100: ");
        }
        return datos;
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }

    static void Mostrar(string[] n, double[] c)
    {
        for (int i = 0; i < n.Length; i++) Console.WriteLine($"{n[i]}: {c[i]}");
    }
}