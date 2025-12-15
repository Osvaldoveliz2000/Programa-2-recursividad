using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el tamaño del arreglo: ");
        int tamaño = int.Parse(Console.ReadLine());

        int[] arreglo = new int[tamaño];

        for (int i = 0; i < tamaño; i++)
        {
            Console.Write("Ingrese el valor en la posición " + i + ": ");
            arreglo[i] = int.Parse(Console.ReadLine());
        }

        int suma = Suma(arreglo, arreglo.Length - 1);

        Console.WriteLine("La suma de los elementos es: " + suma);
        Console.ReadKey();
    }

    static int Suma(int[] arreglo, int indice)
    {
        if (indice < 0)
            return 0;

        return arreglo[indice] + Suma(arreglo, indice - 1);
    }
}
