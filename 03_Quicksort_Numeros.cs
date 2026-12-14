using System;

class Program
{
    static long comparaciones, llamadas;

    static void Main()
    {
        int[] datos = new int[20];
        for (int i = 0; i < datos.Length; i++)
        {
            Console.Write($"Número entero {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out datos[i]))
                Console.Write("Entrada inválida. Ingresa un entero: ");
        }

        int[] original = (int[])datos.Clone();
        Console.WriteLine("\nOriginal: " + string.Join(", ", original));
        QuickSort(datos, 0, datos.Length - 1);
        Console.WriteLine("Ordenado: " + string.Join(", ", datos));
        Console.WriteLine($"Comparaciones: {comparaciones} | Llamadas recursivas: {llamadas}");
    }

    static void QuickSort(int[] a, int inicio, int fin)
    {
        llamadas++;
        if (inicio < fin)
        {
            int p = Particionar(a, inicio, fin);
            QuickSort(a, inicio, p - 1);
            QuickSort(a, p + 1, fin);
        }
    }

    static int Particionar(int[] a, int inicio, int fin)
    {
        int pivote = a[fin], i = inicio - 1;
        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;
            if (a[j] <= pivote)
            { i++; (a[i], a[j]) = (a[j], a[i]); }
        }
        (a[i + 1], a[fin]) = (a[fin], a[i + 1]);
        return i + 1;
    }
}