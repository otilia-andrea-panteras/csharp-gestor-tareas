using System;
using System.Collections.Generic;

namespace GestorTareas
{
    public class Tarea
    {
        public string Descripcion { get; set; } = string.Empty;
        public bool Completada { get; set; }
    }

    class Program
    {
        static List<Tarea> tareas = new List<Tarea>();

        static void Main()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("1. Agregar Tarea | 2. Listar | 3. Salir");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Descripción: ");
                        tareas.Add(new Tarea { Descripcion = Console.ReadLine() ?? "" });
                        break;
                    case "2":
                        foreach (var t in tareas)
                            Console.WriteLine($"- [{(t.Completada ? "X" : " ")}] {t.Descripcion}");
                        break;
                    case "3":
                        salir = true;
                        break;
                }
            }
        }
    }
}