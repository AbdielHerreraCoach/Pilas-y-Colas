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

        public bool Enqueue(int dato)
        {
            if (fin == max - 1)
                return false;

            cola[++fin] = dato;
            return true;
        }

        public bool Dequeue()
        {
            if (frente > fin)
                return false;

            frente++;
            return true;
        }

        public string Mostrar()
        {
            if (frente > fin)
                return "Cola vacía";

            string resultado = "Contenido de la cola:\n";
            for (int i = frente; i <= fin; i++)
                resultado += cola[i] + "\n";

            return resultado;
        }
    }
}
