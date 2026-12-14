using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Número de transacciones a generar: ");
        int n = LeerEntero(1, 1000);
        Random rnd = new Random();
        string archivo = "transacciones.txt";
        List<string> datos = new List<string>();
        for (int i = 0; i < n; i++)
            datos.Add($"{rnd.Next(1000, 999999)}|Operacion_{i + 1}|{rnd.Next(100, 10000) / 100.0:0.00}");
        File.WriteAllLines(archivo, datos);

        Console.WriteLine("\nPrimeros registros originales:");
        Mostrar(archivo);
        int pasadas = OrdenarMezclaDirecta(archivo);
        Console.WriteLine("\nRegistros ordenados por número de operación:");
        Mostrar(archivo);
        Console.WriteLine($"\nPasadas: {pasadas} | Registros procesados: {n}");
        Console.WriteLine($"Archivo: {Path.GetFullPath(archivo)}");
    }

    static int OrdenarMezclaDirecta(string archivo)
    {
        string f1 = "trans_A.tmp", f2 = "trans_B.tmp";
        int longitud = 1, pasadas = 0;
        while (true)
        {
            string[] d = File.ReadAllLines(archivo);
            int corridas = 0;
            using (var a = new StreamWriter(f1))
            using (var b = new StreamWriter(f2))
            {
                int i = 0; bool turno = true;
                while (i < d.Length)
                {
                    var w = turno ? a : b;
                    int fin = Math.Min(i + longitud, d.Length);
                    while (i < fin) w.WriteLine(d[i++]);
                    turno = !turno; corridas++;
                }
            }
            if (corridas <= 1) break;
            string[] A = File.ReadAllLines(f1), B = File.ReadAllLines(f2);
            var salida = new List<string>();
            int x = 0, y = 0;
            while (x < A.Length || y < B.Length)
            {
                int fx = Math.Min(x + longitud, A.Length), fy = Math.Min(y + longitud, B.Length);
                while (x < fx && y < fy)
                    if (Clave(A[x]) <= Clave(B[y])) salida.Add(A[x++]); else salida.Add(B[y++]);
                while (x < fx) salida.Add(A[x++]);
                while (y < fy) salida.Add(B[y++]);
            }
            File.WriteAllLines(archivo, salida);
            longitud *= 2; pasadas++;
        }
        File.Delete(f1); File.Delete(f2);
        return pasadas;
    }

    static int Clave(string s) => int.Parse(s.Split('|')[0]);
    static void Mostrar(string archivo)
    {
        string[] lineas = File.ReadAllLines(archivo);
        for (int i = 0; i < Math.Min(lineas.Length, 15); i++) Console.WriteLine(lineas[i]);
        if (lineas.Length > 15) Console.WriteLine($"... y {lineas.Length - 15} registros más");
    }
    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}