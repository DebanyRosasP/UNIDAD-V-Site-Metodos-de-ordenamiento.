using System;

class Venta
{
    public int Folio;
    public string Descripcion;
    public decimal Cantidad;
    public Venta(int f, string d, decimal c) { Folio = f; Descripcion = d; Cantidad = c; }
}

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de ventas: ");
        int n = LeerEntero(1, 500);
        Venta[] ventas = new Venta[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Folio {i + 1}: ");
            int folio = LeerEntero(0, int.MaxValue);
            Console.Write("Descripción: ");
            string desc = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(desc))
            { Console.Write("Descripción obligatoria: "); desc = Console.ReadLine() ?? ""; }
            Console.Write("Cantidad/importe: ");
            decimal cantidad;
            while (!decimal.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
                Console.Write("Importe inválido: ");
            ventas[i] = new Venta(folio, desc, cantidad);
        }

        Console.WriteLine("\nVentas originales:"); Mostrar(ventas);
        RadixSort(ventas);
        Console.WriteLine("\nVentas ordenadas por folio:"); Mostrar(ventas);
    }

    static void RadixSort(Venta[] a)
    {
        int max = 0;
        foreach (Venta v in a) if (v.Folio > max) max = v.Folio;
        Venta[] salida = new Venta[a.Length];
        for (long exp = 1; max / exp > 0; exp *= 10)
        {
            int[] c = new int[10];
            foreach (Venta v in a) c[(int)((v.Folio / exp) % 10)]++;
            for (int i = 1; i < 10; i++) c[i] += c[i - 1];
            for (int i = a.Length - 1; i >= 0; i--)
            {
                int d = (int)((a[i].Folio / exp) % 10);
                salida[--c[d]] = a[i];
            }
            Array.Copy(salida, a, a.Length);
            if (exp > int.MaxValue / 10) break;
        }
    }

    static void Mostrar(Venta[] a)
    { foreach (Venta v in a) Console.WriteLine($"Folio {v.Folio} | {v.Descripcion} | ${v.Cantidad:0.00}"); }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}