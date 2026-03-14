using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1
{
    public class Nodo
    {
        //atributos de la lista
        public string Nombre;
        public string Carne;
        public double Nota;

        public Nodo Siguiente;

        public Nodo(string nombre, string carne, double nota)
        {
            Nombre = nombre;
            Carne = carne;
            Nota = nota;
            Siguiente = null;


        }

    }


}
