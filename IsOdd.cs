namespace IsOddPkg;

/// <summary>Provides a function for checking whether an integer is odd.</summary>
public static class Odd
{
    /// <summary>Returns true when <paramref name="value"/> is odd.</summary>
    public static bool IsOdd(int value) => value % 2 != 0;
}
