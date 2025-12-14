using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_y_Colas
{
    internal class ColaEstatica
    {
        int[] cola;
        int frente, fin, max;

        public ColaEstatica(int tamaño)
        {
            max = tamaño;
            cola = new int[max];
            frente = 0;
            fin = -1;
        }

        public void Enqueue(int dato)
        {
            if (fin == max - 1)
                Console.WriteLine("Cola llena");
            else
                cola[++fin] = dato;
        }

        public void Dequeue()
        {
            if (frente > fin)
                Console.WriteLine("Cola vacía");
            else
                frente++;
        }

        public void Mostrar()
        {
            if (frente > fin)
            {
                Console.WriteLine("Cola vacía");
                return;
            }

            Console.WriteLine("");
            for (int i = frente; i <= fin; i++)
                Console.WriteLine(cola[i]);
        }
    }
}
