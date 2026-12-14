using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de identificaciones: ");
        int n = LeerEntero(1, 500);
        int[] datos = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Identificación {i + 1} (no negativa): ");
            datos[i] = LeerEntero(0, int.MaxValue);
        }

        Console.WriteLine("\nOriginal: " + string.Join(", ", datos));
        RadixSort(datos);
        Console.WriteLine("Ordenado: " + string.Join(", ", datos));
    }

    static void RadixSort(int[] a)
    {
        int max = 0;
        foreach (int x in a) if (x > max) max = x;
        int[] salida = new int[a.Length];

        // Se procesa primero unidades, después decenas, centenas, etc.
        for (long exp = 1; max / exp > 0; exp *= 10)
        {
            int[] conteo = new int[10];
            for (int i = 0; i < a.Length; i++)
                conteo[(int)((a[i] / exp) % 10)]++;

            for (int i = 1; i < 10; i++) conteo[i] += conteo[i - 1];

            // Distribución estable en el arreglo auxiliar.
            for (int i = a.Length - 1; i >= 0; i--)
            {
                int digito = (int)((a[i] / exp) % 10);
                salida[--conteo[digito]] = a[i];
            }
            Array.Copy(salida, a, a.Length);
            if (exp > int.MaxValue / 10) break;
        }
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}