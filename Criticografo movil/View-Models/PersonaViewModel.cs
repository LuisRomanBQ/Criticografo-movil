using Criticografo_movil.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Criticografo_movil.View_Models
{
    class PersonaViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Persona persona = new Persona();
        public ICommand CriticarCommand { get; }
        public PersonaViewModel()
        {
            CriticarCommand = new Command(Criticar);
        }
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string nombre
        {
            get
            {
                return persona.Nombre;
            }
            set
            {
                if (persona.Nombre != value)
                {
                    persona.Nombre = value;
                    OnPropertyChanged();
                }
            }
        }
        public string critica
        {
            get
            {
                return critica;
            }
            set
            {
                if(critica != value)
                {
                    critica = value;
                    OnPropertyChanged();
                }
            }
        }
        public string genero
        {
            get
            {
                return persona.Genero;
            }
            set
            {
                if (persona.Genero != value)
                {
                    persona.Genero = value;
                    OnPropertyChanged();
                }
            }
        }
        public List<string> atributos
        {
            get
            {
                return persona.Caracteristicas;
            }
            set
            {
                if(persona.Caracteristicas != value)
                {
                    persona.Caracteristicas = value;
                    OnPropertyChanged();
                }
            }
        }
        public void Criticar()
        {
            if(string.IsNullOrEmpty(nombre) || atributos.Count == 0 || string.IsNullOrEmpty(genero))
            {
                critica = "Favor de introducir nombre, genero y seleccionar al menos un atributo";
                return;
            }
            else if(atributos.Count == 1)
            {
                critica = $"{nombre} es {atributos[0]}";
            }
            else if (atributos.Count == 2)
            {
                critica = $"{nombre} es {atributos[0]} y {atributos[1]}";
            }
            else
            {
                critica = $"{nombre} es {string.Join(", ", atributos.Take(atributos.Count - 1)) + " y " + atributos.Last()}";
            }
        }
    }
}
