using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_y_Colas
{
    internal class PilaEstatica
    {
        int[] pila;
        int tope;
        int max;

        public PilaEstatica(int tamaño)
        {
            max = tamaño;
            pila = new int[max];
            tope = -1;
        }

        public void Push(int dato)
        {
            if (tope == max - 1)
                Console.WriteLine("Pila llena");
            else
                pila[++tope] = dato;
        }

        public void Pop()
        {
            if (tope == -1)
                Console.WriteLine("Pila vacía");
            else
                tope--;
        }

        public void Mostrar()
        {
            if (tope == -1)
            {
                Console.WriteLine("Pila vacía");
                return;
            }

            Console.WriteLine("");
            for (int i = tope; i >= 0; i--)
                Console.WriteLine(pila[i]);
        }
    }
}
