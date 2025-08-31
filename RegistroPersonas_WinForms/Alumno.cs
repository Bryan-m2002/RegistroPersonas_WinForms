using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroPersonas_WinForms
{
    internal class Alumno : Persona
    {
        public string Carrera { get; set; }


        public Alumno(string nombre, string apellido, int edad, string carrera)
        : base(nombre, apellido, edad)
        {
            Carrera = carrera;
        }


        public override string MostrarDatos()
        {
            return $"Alumno: {Nombre} {Apellido}, Edad: {Edad}, Carrera: {Carrera}";
        }
    }
}
