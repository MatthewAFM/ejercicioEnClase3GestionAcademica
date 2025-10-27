using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ejercicioEnClase3GestionAcademica
{
    class Program
    {
        static void Main(string[] args)
        {
            string csvPath = "students_with_grades.csv";

            // Cargar estudiantes
            List<Student> students = LoadStudentsFromCsv(csvPath);

            Console.WriteLine($"Estudiantes cargados: {students.Count}\n");

            // a) Estudiantes aprobados (nota >= 70)
            var aprobados = students.Where(s => s.Grade >= 70).OrderByDescending(s => s.Grade);
            Console.WriteLine("=== A) Estudiantes aprobados (>=70) ===");
            foreach (var s in aprobados) Console.WriteLine(s);
            Console.WriteLine();

            // b) Top 5 por curso
            Console.WriteLine("=== B) Top 5 por curso ===");
            var top5 = students
                .GroupBy(s => s.Course)
                .Select(g => new { Curso = g.Key, Top5 = g.OrderByDescending(s => s.Grade).Take(5) });

            foreach (var grupo in top5)
            {
                Console.WriteLine($"Curso: {grupo.Curso}");
                foreach (var s in grupo.Top5) Console.WriteLine("   " + s);
            }
            Console.WriteLine();

            // c) Promedio por curso
            Console.WriteLine("=== C) Promedio por curso ===");
            var promedio = students
                .GroupBy(s => s.Course)
                .Select(g => new { Curso = g.Key, Promedio = g.Average(s => s.Grade) });

            foreach (var p in promedio)
                Console.WriteLine($"{p.Curso}: {p.Promedio:F2}");
            Console.WriteLine();

            // d) Top 10 global
            Console.WriteLine("=== D) Top 10 global ===");
            var top10 = students.OrderByDescending(s => s.Grade).Take(10).ToList();
            int rank = 1;
            foreach (var s in top10) Console.WriteLine($"#{rank++:00} {s}");
            Console.WriteLine();

            // e) Ranking global
            Console.WriteLine("=== E) Ranking global ===");
            var ranking = students.OrderByDescending(s => s.Grade)
                                  .Select((s, i) => new { Pos = i + 1, Student = s });
            foreach (var r in ranking.Take(15)) Console.WriteLine($"Pos {r.Pos:00} - {r.Student}");
            Console.WriteLine();

            // f) Mejor estudiante por curso
            Console.WriteLine("=== F) Mejor estudiante por curso ===");
            var mejores = students
                .GroupBy(s => s.Course)
                .Select(g => g.OrderByDescending(s => s.Grade).First());
            foreach (var m in mejores)
                Console.WriteLine($"{m.Course}: {m.FullName} ({m.Grade:F2})");
            Console.WriteLine();

            // g) Estudiantes por intervalos
            Console.WriteLine("=== G) Estudiantes por intervalos ===");
            var intervalos = new[]
            {
                new { Rango = "0-59", Lista = students.Where(s => s.Grade < 60) },
                new { Rango = "60-79", Lista = students.Where(s => s.Grade >= 60 && s.Grade < 80) },
                new { Rango = "80-100", Lista = students.Where(s => s.Grade >= 80) }
            };

            foreach (var grupo in intervalos)
            {
                Console.WriteLine($"Intervalo {grupo.Rango} ({grupo.Lista.Count()} estudiantes)");
                foreach (var s in grupo.Lista.Take(5)) Console.WriteLine("   " + s);
            }
            Console.WriteLine();

            // h) Exportar resultados a .txt
            ExportarResultados(students, "resultados_consultas.txt");
            Console.WriteLine("Archivo 'resultados_consultas.txt' creado correctamente");
        }

        // Cargar datos del CSV
        static List<Student> LoadStudentsFromCsv(string path)
        {
            var lista = new List<Student>();

            if (!File.Exists(path))
            {
                Console.WriteLine($"Archivo no encontrado: {path}");
                return lista;
            }

            var lineas = File.ReadAllLines(path);
            for (int i = 1; i < lineas.Length; i++) // omitir cabecera
            {
                var datos = lineas[i].Split(',');
                if (datos.Length < 5) continue;

                string curso = datos[0];
                string id = datos[1];
                string nombre = datos[2];
                string apellido = datos[3];
                double nota = double.Parse(datos[4], CultureInfo.InvariantCulture);

                lista.Add(new Student(curso, id, nombre, apellido, nota));
            }
            return lista;
        }

        // Exportar resultados a .txt
        static void ExportarResultados(List<Student> estudiantes, string archivo)
        {
            var sb = new StringBuilder();

            sb.AppendLine("REPORTE DE CONSULTAS");
            sb.AppendLine($"Fecha: {DateTime.Now}");
            sb.AppendLine("========================");
            sb.AppendLine();

            // Ejemplo: promedio por curso
            sb.AppendLine("Promedio por curso:");
            var promedio = estudiantes
                .GroupBy(s => s.Course)
                .Select(g => new { Curso = g.Key, Promedio = g.Average(s => s.Grade) });
            foreach (var p in promedio)
                sb.AppendLine($"{p.Curso}: {p.Promedio:F2}");
            sb.AppendLine();

            File.WriteAllText(archivo, sb.ToString());
        }
    }
}
