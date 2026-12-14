using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string archivo = "alumnos.txt";
        Console.Write("Cantidad de alumnos: ");
        int n = LeerEntero(1, 500);
        List<string> registros = new List<string>();
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Matrícula del alumno {i + 1}: ");
            int matricula = LeerEntero(0, int.MaxValue);
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nombre))
            { Console.Write("Nombre obligatorio: "); nombre = Console.ReadLine() ?? ""; }
            registros.Add($"{matricula}|{nombre}");
        }
        File.WriteAllLines(archivo, registros);
        Console.WriteLine("\nArchivo original:");
        MostrarArchivo(archivo);

        int pasadas = MezclaDirecta(archivo);
        Console.WriteLine("\nArchivo ordenado:");
        MostrarArchivo(archivo);
        Console.WriteLine($"\nPasadas realizadas: {pasadas}");
        Console.WriteLine($"Archivo guardado en: {Path.GetFullPath(archivo)}");
    }

    static int MezclaDirecta(string archivo)
    {
        string aux1 = "alumnos_A.tmp", aux2 = "alumnos_B.tmp";
        int pasadas = 0, longitud = 1;
        while (true)
        {
            string[] datos = File.ReadAllLines(archivo);
            int corridas = 0;
            using (StreamWriter a = new StreamWriter(aux1))
            using (StreamWriter b = new StreamWriter(aux2))
            {
                int pos = 0; bool enA = true;
                while (pos < datos.Length)
                {
                    StreamWriter destino = enA ? a : b;
                    int limite = Math.Min(pos + longitud, datos.Length);
                    for (; pos < limite; pos++) destino.WriteLine(datos[pos]);
                    enA = !enA; corridas++;
                }
            }
            if (corridas <= 1) break;

            string[] A = File.ReadAllLines(aux1), B = File.ReadAllLines(aux2);
            List<string> salida = new List<string>();
            int ia = 0, ib = 0;
            while (ia < A.Length || ib < B.Length)
            {
                int finA = Math.Min(ia + longitud, A.Length);
                int finB = Math.Min(ib + longitud, B.Length);
                while (ia < finA && ib < finB)
                {
                    if (Clave(A[ia]) <= Clave(B[ib])) salida.Add(A[ia++]);
                    else salida.Add(B[ib++]);
                }
                while (ia < finA) salida.Add(A[ia++]);
                while (ib < finB) salida.Add(B[ib++]);
            }
            File.WriteAllLines(archivo, salida);
            longitud *= 2;
            pasadas++;
        }
        File.Delete(aux1); File.Delete(aux2);
        return pasadas;
    }

    static int Clave(string registro) => int.Parse(registro.Split('|')[0]);
    static void MostrarArchivo(string archivo)
    { foreach (string linea in File.ReadAllLines(archivo)) Console.WriteLine(linea.Replace("|", " - ")); }

    static int LeerEntero(int min, int max)
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x) || x < min || x > max)
            Console.Write($"Ingresa un entero entre {min} y {max}: ");
        return x;
    }
}