using System;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;

class HaloGeneric
{
    public static void SapaUser<T>(T input)
    {
        Console.WriteLine("Halo user " + input);
    }
}

class DataGeneric<T>
{
    private T data;

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric.SapaUser("Rosa");

        DataGeneric<string> dg = new DataGeneric<string>("103022400022");
        dg.PrintData();
    }
}
