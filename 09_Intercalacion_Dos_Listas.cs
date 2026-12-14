using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("LISTA 1 (se capturará ordenada)");
        int[] a = CapturarLista();
        Console.WriteLine("LISTA 2 (se capturará ordenada)");
        int[] b = CapturarLista();
        int[] resultado = new int[a.Length + b.Length];
        long comparaciones = Intercalar(a, b, resultado);

        Console.WriteLine("\nLista 1: " + string.Join(", ", a));
        Console.WriteLine("Lista 2: " + string.Join(", ", b));
        Console.WriteLine("Resultado: " + string.Join(", ", resultado));
        Console.WriteLine("Comparaciones durante intercalación: " + comparaciones);
    }

    static int[] CapturarLista()
    {
        Console.Write("Cantidad de números: ");
        int n = LeerEntero(1, 500);
        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Número {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out a[i]) || (i > 0 && a[i] < a[i - 1]))
                Console.Write("Número inválido: debe ser entero y no menor que el anterior: ");
        }
        return a;
    }

    static long Intercalar(int[] a, int[] b, int[] r)
    {
        int i = 0, j = 0, k = 0;
        long comp = 0;
        while (i < a.Length && j < b.Length)
        {
            comp++;
            if (a[i] <= b[j]) r[k++] = a[i++];
            else r[k++] = b[j++];
        }
        while (i < a.Length) r[k++] = a[i++];
        while (j < b.Length) r[k++] = b[j++];
        return comp;
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}