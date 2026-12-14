using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de mediciones: ");
        int n = LeerEntero(1, 200);
        double[] tiempos = new double[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Tiempo {i + 1}: ");
            while (!double.TryParse(Console.ReadLine(), out tiempos[i]) || tiempos[i] < 0)
                Console.Write("Tiempo inválido. Ingresa un valor no negativo: ");
        }

        Console.WriteLine("\nOriginal: " + string.Join(", ", tiempos));
        long comparaciones = 0, movimientos = 0;
        for (int gap = n / 2; gap > 0; gap /= 2)
            for (int i = gap; i < n; i++)
            {
                double temp = tiempos[i];
                int j = i;
                while (j >= gap)
                {
                    comparaciones++;
                    if (tiempos[j - gap] <= temp) break;
                    tiempos[j] = tiempos[j - gap];
                    movimientos++;
                    j -= gap;
                }
                tiempos[j] = temp;
                movimientos++;
            }

        Console.WriteLine("Ordenado: " + string.Join(", ", tiempos));
        Console.WriteLine($"Comparaciones: {comparaciones} | Movimientos: {movimientos}");
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}