using System;
using Pilas_y_Colas;

class Program
{
    static void Main()
    {
        PilaEstatica pila = new PilaEstatica(5);
        ColaEstatica cola = new ColaEstatica(5);

        Console.WriteLine("PILA");
        pila.Push(10);
        pila.Push(20);
        pila.Push(30);
        Console.WriteLine(pila.Mostrar());

        pila.Pop();
        Console.WriteLine("Después de Pop:");
        Console.WriteLine(pila.Mostrar());

        Console.WriteLine("\nCOLA");
        cola.Enqueue(1);
        cola.Enqueue(2);
        cola.Enqueue(3);
        Console.WriteLine(cola.Mostrar());

        cola.Dequeue();
        Console.WriteLine("Después de Dequeue:");
        Console.WriteLine(cola.Mostrar());

        Console.ReadKey();
    }
}
