using System;

class Program
{
    static long comparaciones, intercambios;

    static void Main()
    {
        Console.Write("Cantidad de participantes: ");
        int n = LeerEntero(1, 100);
        string[] nombres = new string[n];
        int[] puntos = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre del participante {i + 1}: ");
            nombres[i] = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombres[i]))
            { Console.Write("Nombre inválido: "); nombres[i] = Console.ReadLine() ?? ""; }
            Console.Write($"Puntuación de {nombres[i]}: ");
            puntos[i] = LeerEntero(0, int.MaxValue);
        }

        Console.WriteLine("\nRanking original:"); Mostrar(nombres, puntos);
        QuickSort(puntos, nombres, 0, n - 1);
        Console.WriteLine("\nRANKING FINAL (mayor puntuación primero)");
        for (int i = 0; i < n; i++) Console.WriteLine($"{i + 1}. {nombres[i]} - {puntos[i]} puntos");
        Console.WriteLine($"Comparaciones: {comparaciones} | Intercambios: {intercambios}");
    }

    static void QuickSort(int[] p, string[] n, int izq, int der)
    {
        if (izq >= der) return;
        int pivote = p[der], i = izq - 1;
        for (int j = izq; j < der; j++)
        {
            comparaciones++;
            if (p[j] >= pivote)
            {
                i++;
                Intercambiar(p, n, i, j);
            }
        }
        Intercambiar(p, n, i + 1, der);
        int pos = i + 1;
        QuickSort(p, n, izq, pos - 1);
        QuickSort(p, n, pos + 1, der);
    }

    static void Intercambiar(int[] p, string[] n, int i, int j)
    {
        if (i == j) return;
        (p[i], p[j]) = (p[j], p[i]);
        (n[i], n[j]) = (n[j], n[i]);
        intercambios++;
    }

    static void Mostrar(string[] n, int[] p)
    { for (int i = 0; i < n.Length; i++) Console.WriteLine($"{n[i]}: {p[i]}"); }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}