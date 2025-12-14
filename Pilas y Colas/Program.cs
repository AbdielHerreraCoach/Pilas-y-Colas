using Pilas_y_Colas;

{
    PilaEstatica pila = new PilaEstatica(5);
    ColaEstatica cola = new ColaEstatica(5);

    Console.WriteLine("PILA");
    pila.Push(10);
    pila.Push(20);
    pila.Push(30);
    pila.Mostrar();
    pila.Pop();
    pila.Mostrar();

    Console.WriteLine("\nCOLA");
    cola.Enqueue(1);
    cola.Enqueue(2);
    cola.Enqueue(3);
    cola.Mostrar();
    cola.Dequeue();
    cola.Mostrar();

    Console.ReadKey();
}