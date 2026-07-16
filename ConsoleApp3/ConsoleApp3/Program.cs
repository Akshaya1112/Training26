using System.ComponentModel.DataAnnotations;

namespace ConsoleApp3
{
    public class WaitForCoolerDay
    
    {
        static void Main(string[] args)
        {
            int[] temp = { 30, 31, 29, 32, 28, 27, 30, 25 };
            int[] result;
            int count = 1;
            int maximum = temp[0];
            for (int i = 1; i < temp.Length; i++)
            {
                for (int j = i + 1; j < temp.Length; i++)
                {
                    if (temp[i] < maximum)
                    {

                        Console.WriteLine("Indices" + i + j);
                        return;
                    }

                }


            }

        }
    }
}