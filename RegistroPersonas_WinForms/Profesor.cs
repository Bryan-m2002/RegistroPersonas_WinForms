using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroPersonas_WinForms
{
    internal class Profesor : Persona
    {
        public string Materia { get; set; }


        public Profesor(string nombre, string apellido, int edad, string materia)
        : base(nombre, apellido, edad)
        {
            Materia = materia;
        }


        public override string MostrarDatos()
        {
            return $"Profesor: {Nombre} {Apellido}, Edad: {Edad}, Materia: {Materia}";
        }
    }
}
