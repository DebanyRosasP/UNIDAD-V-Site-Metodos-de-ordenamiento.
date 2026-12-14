using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de calificaciones: ");
        int n = LeerEntero(2, 500);
        Random r = new Random();
        int[] valores = new int[n];
        for (int i = 0; i < n; i++) valores[i] = r.Next(0, 101);

        string archivo = "calificaciones_naturales.txt";
        File.WriteAllLines(archivo, Array.ConvertAll(valores, x => x.ToString()));
        Console.WriteLine("\nArchivo original: " + string.Join(", ", valores));

        (int corridas, int pasadas) = MezclaNatural(archivo);
        Console.WriteLine("Archivo ordenado: " + string.Join(", ", File.ReadAllLines(archivo)));
        Console.WriteLine($"Corridas naturales detectadas en la primera distribución: {corridas}");
        Console.WriteLine($"Pasadas de mezcla: {pasadas}");
        Console.WriteLine($"Archivo: {Path.GetFullPath(archivo)}");
    }

    static (int, int) MezclaNatural(string archivo)
    {
        string f1 = "calif_A.tmp", f2 = "calif_B.tmp";
        int corridasIniciales = 0, pasadas = 0;
        while (true)
        {
            int[] d = Array.ConvertAll(File.ReadAllLines(archivo), int.Parse);
            var A = new List<List<int>>();
            var B = new List<List<int>>();
            int i = 0; bool turno = true;
            while (i < d.Length)
            {
                var corrida = new List<int> { d[i++] };
                while (i < d.Length && d[i] >= corrida[corrida.Count - 1])
                    corrida.Add(d[i++]);
                (turno ? A : B).Add(corrida);
                turno = !turno;
            }
            int total = A.Count + B.Count;
            if (pasadas == 0) corridasIniciales = total;
            using (var w = new StreamWriter(f1))
                foreach (var c in A) w.WriteLine(string.Join(",", c));
            using (var w = new StreamWriter(f2))
                foreach (var c in B) w.WriteLine(string.Join(",", c));
            if (total <= 1) break;

            var nueva = new List<int>();
            for (int k = 0; k < Math.Max(A.Count, B.Count); k++)
            {
                if (k < A.Count && k < B.Count) nueva.AddRange(Fusionar(A[k], B[k]));
                else if (k < A.Count) nueva.AddRange(A[k]);
                else nueva.AddRange(B[k]);
            }
            File.WriteAllLines(archivo, Array.ConvertAll(nueva.ToArray(), x => x.ToString()));
            pasadas++;
        }
        File.Delete(f1); File.Delete(f2);
        return (corridasIniciales, pasadas);
    }

    static List<int> Fusionar(List<int> a, List<int> b)
    {
        var r = new List<int>(); int i = 0, j = 0;
        while (i < a.Count && j < b.Count)
            if (a[i] <= b[j]) r.Add(a[i++]); else r.Add(b[j++]);
        while (i < a.Count) r.Add(a[i++]);
        while (j < b.Count) r.Add(b[j++]);
        return r;
    }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}