using System;

class Program 
   {
   static void Main (string[] args) {
      int[] temperatures = { 30, 31, 29, 32, 28, 27, 30, 25 };

      for (int i = 0; i < temperatures.Length; i++) {
         bool found = false;

         for (int j = i + 1; j < temperatures.Length; j++) {
            if (temperatures[j] < temperatures[i]) {
               Console.WriteLine (j - i);
               found = true;
               break;
            }
         }
         if (found == false) {
            Console.WriteLine (0);
         }
      }
   }
}