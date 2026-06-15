using System;

namespace Artem_Arrays;

private void Main()
{
    while (true)
    {
        Console.WriteLine("Choose Array length");



        int length = Convert.ToInt16(Console.ReadLine());

        int[] nums = new int[length];



        Console.WriteLine("Choose the number or write random");

        Console.ReadLine();

        int arrNum = Convert.ToInt16(Console.ReadLine);

        for (int i = 0; i < length; i++)
        {
            nums[i] = arrNum;
        }







    }


}