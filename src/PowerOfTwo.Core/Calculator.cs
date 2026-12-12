namespace PowerOfTwo.Core;

public static class Calculator
{
    public static int FindMinK(int n)
    {
        if (n <= 0)
            throw new ArgumentException("n должно быть натуральным числом", nameof(n));

        int k = 0;
        while (Math.Pow(2, k) < n)
            k++;
        return k;
    }
}