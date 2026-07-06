using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PixelQuest
{

    class Personaje
    {
        private string _nombre;

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _nombre = value;
            }
        }


        public Personaje(string nombre)
        {
            Nombre = nombre;
        }


        public virtual string Atacar()
        {
            return Nombre + " ataca.";
        }
    }


    class Guerrero : Personaje
    {
        private int _fuerza;

        public int Fuerza
        {
            get { return _fuerza; }
            set { _fuerza = value; }
        }

        public Guerrero(string nombre, int fuerza) : base(nombre)
        {
            Fuerza = fuerza;
        }

        public override string Atacar()
        {
            return Nombre + " ataca con su espada usando " + Fuerza + " puntos de fuerza.";
        }
    }

    class Mago : Personaje
    {
        private int _mana;

        public int Mana
        {
            get { return _mana; }
            set { _mana = value; }
        }

        public Mago(string nombre, int mana) : base(nombre)
        {
            Mana = mana;
        }

        public override string Atacar()
        {
            return Nombre + " lanza un hechizo usando " + Mana + " puntos de maná.";
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            List<Personaje> equipo = new List<Personaje>();

            equipo.Add(new Guerrero("Thor", 80));
            equipo.Add(new Mago("Merlin", 100));

            foreach (Personaje personaje in equipo)
            {
                Console.WriteLine(personaje.Atacar());
            }

            Console.ReadKey();
        }
    }

}