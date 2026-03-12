using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number to check whether it is an Armstrong num: ");
        int num = Convert.ToInt32(Console.ReadLine());
        int original = num;
        int sum = 0;
        while (num != 0)
        {
            int digit = num % 10;
            sum = sum + (digit * digit * digit);
            num = num / 10;
        }
        if (sum == original)
            Console.WriteLine(original + " is an Armstrong number");
        else
            Console.WriteLine(original + " is not an Armstrong number");
    }
}