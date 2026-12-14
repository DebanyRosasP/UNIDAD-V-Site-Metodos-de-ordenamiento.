using System;

class Program
{
    static void Main()
    {
        const int N = 10;
        string[] productos = new string[N];
        decimal[] precios = new decimal[N];

        for (int i = 0; i < N; i++)
        {
            Console.Write($"Nombre del producto {i + 1}: ");
            productos[i] = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(productos[i]))
            { Console.Write("Nombre no válido: "); productos[i] = Console.ReadLine() ?? ""; }
            Console.Write($"Precio de {productos[i]}: $");
            while (!decimal.TryParse(Console.ReadLine(), out precios[i]) || precios[i] < 0)
                Console.Write("Precio inválido. Ingresa uno no negativo: $");
        }

        Console.WriteLine("\nInventario original:"); Mostrar(productos, precios);
        long comparaciones = 0, intercambios = 0;
        for (int i = 0; i < N - 1; i++)
            for (int j = 0; j < N - 1 - i; j++)
            {
                comparaciones++;
                if (precios[j] > precios[j + 1])
                {
                    (precios[j], precios[j + 1]) = (precios[j + 1], precios[j]);
                    (productos[j], productos[j + 1]) = (productos[j + 1], productos[j]);
                    intercambios++;
                }
            }

        Console.WriteLine("\nInventario ordenado por precio:"); Mostrar(productos, precios);
        Console.WriteLine($"\nMás barato: {productos[0]} (${precios[0]})");
        Console.WriteLine($"Más caro: {productos[N - 1]} (${precios[N - 1]})");
        Console.WriteLine($"Comparaciones: {comparaciones} | Intercambios: {intercambios}");
    }

    static void Mostrar(string[] p, decimal[] v)
    { for (int i = 0; i < p.Length; i++) Console.WriteLine($"{p[i]} - ${v[i]:0.00}"); }
}