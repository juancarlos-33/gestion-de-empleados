using System;
using System.Collections.Generic;
using System.Linq;

class Empleado
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Departamento { get; set; }
    public double Salario { get; set; }
    public bool Activo { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        List<Empleado> empleados = new List<Empleado>()
        {
            new Empleado{Id=1,Nombre="Juan",Departamento="IT",Salario=4500000,Activo=true},
            new Empleado{Id=2,Nombre="Ana",Departamento="ventas",Salario=5200000,Activo=true},
            new Empleado{Id=3,Nombre="Pedro",Departamento="ventas",Salario=6100000,Activo=false},
            new Empleado{Id=4,Nombre="Maria",Departamento="ventas",Salario=4000000,Activo=true},
            new Empleado{Id=5,Nombre="Luis",Departamento="IT",Salario=7000000,Activo=true},
            new Empleado{Id=6,Nombre="Carla",Departamento="ventas",Salario=3000000,Activo=true},
            new Empleado{Id=7,Nombre="Sofia",Departamento="ventas",Salario=5500000,Activo=false},
            new Empleado{Id=8,Nombre="Carlos",Departamento="IT",Salario=8000000,Activo=true},
            new Empleado{Id=9,Nombre="Laura",Departamento="ventas",Salario=4800000,Activo=true},
            new Empleado{Id=10,Nombre="Diego",Departamento="IT",Salario=6200000,Activo=true},
            new Empleado{Id=11,Nombre="Paula",Departamento="ventas",Salario=5100000,Activo=true},
            new Empleado{Id=12,Nombre="Andres",Departamento="ventas",Salario=4500000,Activo=false},
            new Empleado{Id=13,Nombre="Camila",Departamento="IT",Salario=9000000,Activo=true},
            new Empleado{Id=14,Nombre="Jorge",Departamento="ventas",Salario=3500000,Activo=true},
            new Empleado{Id=15,Nombre="Elena",Departamento="IT",Salario=5300000,Activo=true}
        };

        Console.WriteLine("estos son los empleados que estan activos");

        var activos = empleados.Where(e => e.Activo == true);

        foreach (var e in activos)
        {
            Console.WriteLine(e.Nombre + " - " + e.Departamento + " - " + e.Salario);
        }

        Console.WriteLine("\n estos son los empleados del departamento IT");

        var it = empleados.Where(e => e.Departamento == "IT");

        foreach (var e in it)
        {
            Console.WriteLine(e.Nombre + " - " + e.Salario);
        }

        double promedio = empleados.Average(e => e.Salario);

        Console.WriteLine("\neste es el salario promedio:" + promedio);

        var mayor = empleados.OrderByDescending(e => e.Salario).First();

        Console.WriteLine("\neste es el empleado con mayor salario");
        Console.WriteLine(mayor.Nombre + " - " + mayor.Salario);

        int mayoresCinco = empleados.Count(e => e.Salario > 5000000);

        Console.WriteLine("\nempleados que ganan mas de 5.000.000: " + mayoresCinco);

        Console.WriteLine("\nestos son los empleados agrupados por departamento");

        var grupos = empleados.GroupBy(e => e.Departamento);

        foreach (var grupo in grupos)
        {
            Console.WriteLine("\nDepartamento: " + grupo.Key);

            foreach (var e in grupo)
            {
                Console.WriteLine(e.Nombre + " - " + e.Salario);
            }
        }

        Console.ReadLine();
    }
}
