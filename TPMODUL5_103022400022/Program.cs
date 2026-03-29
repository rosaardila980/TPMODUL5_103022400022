using System;
using System.Runtime.Intrinsics.X86;

class HaloGeneric
{
    public static void SapaUser<T>(T input)
    {
        Console.WriteLine("Halo user " + input);
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric.SapaUser("Rosa");
    }
}
