using System;

class Program
{
    static int Knapsack(int[] weights, int[] values, int capacity)
    {
        int n = weights.Length;

        int[,] dp = new int[n + 1, capacity + 1];

        for (int i = 1; i <= n; i++)
        {
            for (int j = 0; j <= capacity; j++)
            {
                if (weights[i - 1] > j)
                {
                    dp[i, j] = dp[i - 1, j];
                }
                else
                {
                    int exclude = dp[i - 1, j];

                    int include = values[i - 1] +
                                  dp[i - 1, j - weights[i - 1]];

                    dp[i, j] = Math.Max(exclude, include);
                }
            }
        }

        return dp[n, capacity];
    }

    static void Main()
    {
        int[] weights = { 1, 2, 5, 6, 7 };

        int[] values = { 1, 6, 18, 22, 28 };

        int capacity = 11;

        int result = Knapsack(weights, values, capacity);

        Console.WriteLine("Maximum Value: " + result);
    }
}

