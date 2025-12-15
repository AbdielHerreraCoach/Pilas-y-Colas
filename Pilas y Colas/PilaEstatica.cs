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

        public bool Push(int dato)
        {
            if (tope == max - 1)
                return false;

            pila[++tope] = dato;
            return true;
        }

        public bool Pop()
        {
            if (tope == -1)
                return false;

            tope--;
            return true;
        }

        public string Mostrar()
        {
            if (tope == -1)
                return "Pila vacía";

            string resultado = "Contenido de la pila:\n";
            for (int i = tope; i >= 0; i--)
                resultado += pila[i] + "\n";

            return resultado;
        }
    }
}
