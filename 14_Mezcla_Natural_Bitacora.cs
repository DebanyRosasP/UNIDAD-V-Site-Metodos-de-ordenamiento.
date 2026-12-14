using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de registros de bitácora: ");
        int n = LeerEntero(2, 500);
        Random r = new Random();
        string archivo = "bitacora.txt";
        var registros = new List<string>();
        for (int i = 0; i < n; i++)
        {
            int clave = r.Next(1, 100000);
            registros.Add($"{clave}|Evento_{i + 1}");
        }
        File.WriteAllLines(archivo, registros);

        Console.WriteLine("\nBitácora original:");
        Mostrar(archivo);
        (int corridas, int pasadas) = OrdenarNatural(archivo);
        Console.WriteLine("\nBitácora ordenada por clave:");
        Mostrar(archivo);
        Console.WriteLine($"\nCorridas naturales iniciales: {corridas} | Pasadas: {pasadas}");
        Console.WriteLine($"Archivo: {Path.GetFullPath(archivo)}");
    }

    static (int, int) OrdenarNatural(string archivo)
    {
        string f1 = "bitacora_A.tmp", f2 = "bitacora_B.tmp";
        int iniciales = 0, pasadas = 0;
        while (true)
        {
            string[] datos = File.ReadAllLines(archivo);
            var A = new List<List<string>>();
            var B = new List<List<string>>();
            int i = 0; bool turno = true;
            while (i < datos.Length)
            {
                var corrida = new List<string> { datos[i++] };
                while (i < datos.Length && Clave(datos[i]) >= Clave(corrida[corrida.Count - 1]))
                    corrida.Add(datos[i++]);
                (turno ? A : B).Add(corrida);
                turno = !turno;
            }
            int total = A.Count + B.Count;
            if (pasadas == 0) iniciales = total;
            File.WriteAllLines(f1, A.ConvertAll(c => string.Join(";", c)));
            File.WriteAllLines(f2, B.ConvertAll(c => string.Join(";", c)));
            if (total <= 1) break;

            var resultado = new List<string>();
            for (int k = 0; k < Math.Max(A.Count, B.Count); k++)
            {
                if (k < A.Count && k < B.Count) resultado.AddRange(Fusionar(A[k], B[k]));
                else if (k < A.Count) resultado.AddRange(A[k]);
                else resultado.AddRange(B[k]);
            }
            File.WriteAllLines(archivo, resultado);
            pasadas++;
        }
        File.Delete(f1); File.Delete(f2);
        return (iniciales, pasadas);
    }

    static List<string> Fusionar(List<string> a, List<string> b)
    {
        var r = new List<string>(); int i = 0, j = 0;
        while (i < a.Count && j < b.Count)
            if (Clave(a[i]) <= Clave(b[j])) r.Add(a[i++]); else r.Add(b[j++]);
        while (i < a.Count) r.Add(a[i++]);
        while (j < b.Count) r.Add(b[j++]);
        return r;
    }

    static int Clave(string registro) => int.Parse(registro.Split('|')[0]);
    static void Mostrar(string archivo)
    { foreach (string x in File.ReadAllLines(archivo)) Console.WriteLine(x.Replace("|", " - ")); }
    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}