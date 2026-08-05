using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProyectoHerencias.Clases
{
    public class Civil
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateOnly FechaNacimiento { get; set; }

        public Civil (string cedula, string nombre, double salarioBase)
        {
            Cedula = cedula;
            Nombre = nombre;
            Apellido = apellido;
            FechaNacimiento = FechaNacimiento ;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"CI: {Cedula} | Nombre: {Nombre} | Salario Base: ${SalarioBase}");
        }
    }
}

