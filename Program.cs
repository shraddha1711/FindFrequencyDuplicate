using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of elements in the array:");
        int size = Convert.ToInt32(Console.ReadLine());

        int[] arrayElement = new int[size]; 
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine("Enter element " + (i + 1) + ":");
            arrayElement[i] = Convert.ToInt32(Console.ReadLine());
        }

        bool[] counted = new bool[size]; 

        Console.WriteLine("Duplicate elements and their frequency:");

        for (int i = 0; i < size; i++)
        {
            if (counted[i])
                continue;

            int count = 1;
            for (int j = i + 1; j < size; j++)
            {
                if (arrayElement[i] == arrayElement[j])
                {
                    count++;
                    counted[j] = true;
                }
            }

            if (count > 1)
            {
                Console.WriteLine(arrayElement[i] + " appears " + count + " times.");
            }
        }
    }
}
