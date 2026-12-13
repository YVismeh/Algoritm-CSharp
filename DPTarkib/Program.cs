
using System;
using System.Numerics;

class Program
{
    static BigInteger Combination(int n, int k)
    {
        BigInteger[,] dp = new BigInteger[n + 1, k + 1];

        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= Math.Min(i, k); j++)
            {
                if (j == 0 || i == j)
                {
                    dp[i, j] = 1;
                }
                else
                {
                    dp[i, j] = dp[i - 1, j - 1] + dp[i - 1, j];
                }
            }
        }

        return dp[n, k];
    }

    static void Main()
    {
        Console.Write("Enter n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Enter k: ");
        int k = int.Parse(Console.ReadLine());

        if (n < 0 || k < 0 || k > n)
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        BigInteger result = Combination(n, k);

        Console.WriteLine("Combination = " + result);
    }
}
