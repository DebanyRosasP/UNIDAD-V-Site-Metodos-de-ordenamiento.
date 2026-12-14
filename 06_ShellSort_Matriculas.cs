using System;

class Program
{
    static void Main()
    {
        bool repetir;
        do
        {
            Console.Write("¿Cuántas matrículas capturarás? (mínimo 15): ");
            int n = LeerEntero(15, 500);
            int[] matriculas = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Matrícula {i + 1}: ");
                matriculas[i] = LeerEntero(0, int.MaxValue);
            }

            ShellSort(matriculas);
            Console.WriteLine("\nMatrículas ordenadas:");
            Console.WriteLine(string.Join(", ", matriculas));
            Console.Write("\n¿Deseas ordenar otra secuencia? (S/N): ");
            repetir = (Console.ReadLine() ?? "").Trim().ToUpper() == "S";
        } while (repetir);
    }

    static void ShellSort(int[] a)
    {
        for (int gap = a.Length / 2; gap > 0; gap /= 2)
            for (int i = gap; i < a.Length; i++)
            {
                int temp = a[i], j = i;
                while (j >= gap && a[j - gap] > temp)
                { a[j] = a[j - gap]; j -= gap; }
                a[j] = temp;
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