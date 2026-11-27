using System; //version 1.0.0
   class App {
        static int Subtract(int a, int b) 
        {
            return a - b;
        }
        static void Main() {
           Console.WriteLine("Калькулятор v2.0-GITHUB");
           int result = Subtract(30, 12); 
            Console.WriteLine($"Разность: {result}");
       }
   
   }

