 using System;

class Program
{
    static void Main()
    {
     Console.WriteLine("---punto 1---");
     string[] nombres = ["brandon", "pepe"];

     Console.WriteLine(nombres[0]);
     Console.WriteLine(nombres[1]);
          


     Console.WriteLine("---punto 2---");
     int[] numeros = [2,3,5];
     int promedio = (numeros[0] + numeros[1] + numeros[2]) / 3;      
     Console.WriteLine(promedio);

     Console.WriteLine("---punto 3---");
     int[] numerosPunto3 = [1,2,3,4,5];
     int nMenor = 0;
     int nMayor = 0;
      for(int i = 0 ; i < numerosPunto3.Length; i++)
        {
            if(nMenor < numerosPunto3[i])
            {
                   nMenor = numerosPunto3[i];
            }
        }
     

     Console.WriteLine("---punto 4---");

     Console.WriteLine("---punto 5---");

     Console.WriteLine("---punto 6---");

     Console.WriteLine("---punto 7---");

     Console.WriteLine("---punto 8---");

     Console.WriteLine("---punto 9---");

     Console.WriteLine("---punto 10---");

    
    }
}