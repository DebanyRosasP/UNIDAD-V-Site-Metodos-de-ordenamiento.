using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("CAPTURA DEL GRUPO A");
        double[] a = CapturarGrupo();
        Console.WriteLine("CAPTURA DEL GRUPO B");
        double[] b = CapturarGrupo();

        // Se ordena cada grupo con burbuja antes de intercalarlos.
        Burbuja(a);
        Burbuja(b);
        double[] final = new double[a.Length + b.Length];
        long comparaciones = 0;
        int i = 0, j = 0, k = 0;
        while (i < a.Length && j < b.Length)
        {
            comparaciones++;
            if (a[i] <= b[j]) final[k++] = a[i++];
            else final[k++] = b[j++];
        }
        while (i < a.Length) final[k++] = a[i++];
        while (j < b.Length) final[k++] = b[j++];

        Console.WriteLine("\nGrupo A ordenado: " + string.Join(", ", a));
        Console.WriteLine("Grupo B ordenado: " + string.Join(", ", b));
        Console.WriteLine("Lista consolidada: " + string.Join(", ", final));
        Console.WriteLine("Comparaciones de intercalación: " + comparaciones);
    }

    static double[] CapturarGrupo()
    {
        Console.Write("Cantidad de calificaciones: ");
        int n = LeerEntero(1, 200);
        double[] a = new double[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Calificación {i + 1} (0-100): ");
            while (!double.TryParse(Console.ReadLine(), out a[i]) || a[i] < 0 || a[i] > 100)
                Console.Write("Calificación inválida (0-100): ");
        }
        return a;
    }

    static void Burbuja(double[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
            for (int j = 0; j < a.Length - 1 - i; j++)
                if (a[j] > a[j + 1]) (a[j], a[j + 1]) = (a[j + 1], a[j]);
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}