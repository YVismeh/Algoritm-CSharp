using System;

class Program
{
    static int CoinChange(int[] coins, int amount)
    {
        int n = coins.Length;
        int[,] dp = new int[n + 1, amount + 1];

        int INF = int.MaxValue;

        for (int i = 0; i <= n; i++)
        {
            dp[i, 0] = 1;
        }

        for (int j = 1; j <= amount; j++)
        {
            dp[0, j] = INF;
        }

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= amount; j++)
            {
                if (j < coins[i - 1])
                {
                    dp[i, j] = dp[i - 1, j];
                }
                else
                {
                    int exclude = dp[i - 1, j];

                    int include = INF;

                    if (dp[i, j - coins[i - 1]] != INF)
                    {
                        include = 1 + dp[i, j - coins[i - 1]];
                    }

                    dp[i, j] = Math.Min(exclude, include);
                }
            }
        }

        return dp[n, amount];
    }

    static void Main()
    {
        int[] coins = { 2, 4, 6 };

        int amount = 8;

        int result = CoinChange(coins, amount);

        if (result == int.MaxValue)
        {
            Console.WriteLine("Change is not possible.");
        }
        else
        {
            Console.WriteLine("Minimum number of coins: " + result);
        }
    }
}

