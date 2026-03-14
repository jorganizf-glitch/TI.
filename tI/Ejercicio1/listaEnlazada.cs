using Ejercicio1;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1
{
    class ListaEnlazada
    {
        public Nodo cabeza;

        public void InsertarInicio(string nombre, string carne, double nota)
        {
            Nodo nuevo = new Nodo(nombre, carne, nota);
            nuevo.Siguiente = cabeza;
            cabeza = nuevo;
        }

        public void InsertarFinal(string nombre, string carne, double nota)
        {
            Nodo nuevo = new Nodo(nombre, carne, nota);

            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;

            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            actual.Siguiente = nuevo;
        }

        public void Eliminar(string carne)
        {
            if (cabeza == null) return;

            if (cabeza.Carne == carne)
            {
                cabeza = cabeza.Siguiente;
                return;
            }

            Nodo actual = cabeza;

            while (actual.Siguiente != null && actual.Siguiente.Carne != carne)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
            }
     
        }

        public void InsertarPosicion(string nombre, string carne, double nota, int posicion)
        {
            Nodo nuevo = new Nodo(nombre, carne, nota);

            if (posicion == 0)
            {
                nuevo.Siguiente = cabeza;
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;

            for (int i = 0; i < posicion - 1 && actual.Siguiente != null; i++)
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }


        public Nodo Buscar(string carne)
        {
            Nodo actual = cabeza;

            while (actual != null)
            {
                if (actual.Carne == carne)
                {
                    return actual;
                }

                actual = actual.Siguiente;
            }

            return null;
        }
    }


}