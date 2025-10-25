using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Criticografo_movil.Models
{
    public class Persona
    {
        public string Nombre;
        public string Genero;
        public List<string> Caracteristicas;

        public Persona()
        {

        }
        public Persona(string nombre, string genero, List<string> caracteristicas)
        {
            Nombre = nombre;
            Genero = genero;
            Caracteristicas = caracteristicas;
        }
    }
}
