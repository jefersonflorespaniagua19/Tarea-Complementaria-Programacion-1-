using System;                       //NOMBRE: Jeferson FLores Paniagua
using System.Collections.Generic;   //MATRICULA: 2024-0260

class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public string Historico { get; set; }
}

class GestorPacientes
{
    private List<Paciente> pacientes = new List<Paciente>();
    private int contadorId = 1;

    public void Agregar(Paciente p)
    {
        p.Id = contadorId++;
        pacientes.Add(p);
        Console.WriteLine("Paciente agregado correctamente.");
    }

    public List<Paciente> ObtenerTodos()
    {
        return pacientes;
    }

    public Paciente BuscarPorId(int id)
    {
        return pacientes.Find(p => p.Id == id);
    }

    public void Modificar(Paciente p)
    {
        Console.WriteLine("Paciente modificado.");
    }

    public void Eliminar(int id)
    {
        var p = BuscarPorId(id);
        if (p != null)
        {
            pacientes.Remove(p);
            Console.WriteLine("Paciente eliminado.");
        }
    }
}

class Program
{
    static void Main()
    {
        var gestor = new GestorPacientes();
        bool activo = true;

        while (activo)
        {
            Console.WriteLine("\n--- Sistema de Gestión de Pacientes ---");
            Console.WriteLine("1. Agregar paciente");
            Console.WriteLine("2. Ver todos los pacientes");
            Console.WriteLine("3. Buscar paciente por ID");
            Console.WriteLine("4. Modificar paciente");
            Console.WriteLine("5. Eliminar paciente");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    var nuevo = new Paciente();
                    Console.Write("Nombre: "); nuevo.Nombre = Console.ReadLine();
                    Console.Write("Edad: "); nuevo.Edad = int.Parse(Console.ReadLine());
                    Console.Write("Dirección: "); nuevo.Direccion = Console.ReadLine();
                    Console.Write("Teléfono: "); nuevo.Telefono = Console.ReadLine();
                    Console.Write("Historial médico: "); nuevo.Historico = Console.ReadLine();
                    gestor.Agregar(nuevo);
                    break;

                case "2":
                    var lista = gestor.ObtenerTodos();
                    foreach (var pac in lista)
                    {
                        Console.WriteLine($"ID:{pac.Id} | Nombre:{pac.Nombre} | Edad:{pac.Edad} | Tel:{pac.Telefono}");
                    }
                    break;

                case "3":
                    Console.Write("ID: ");
                    int idBus = int.Parse(Console.ReadLine());
                    var encontrado = gestor.BuscarPorId(idBus);
                    if (encontrado != null)
                    {
                        Console.WriteLine($"Nombre:{encontrado.Nombre}");
                        Console.WriteLine($"Edad:{encontrado.Edad}");
                        Console.WriteLine($"Dirección:{encontrado.Direccion}");
                        Console.WriteLine($"Teléfono:{encontrado.Telefono}");
                        Console.WriteLine($"Histórico:{encontrado.Historico}");
                    }
                    else Console.WriteLine("Paciente no encontrado.");
                    break;

                case "6":
                    activo = false;
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }

        Console.WriteLine("Programa finalizado.");
    }
}
