using System;

namespace SolidDemo;

public interface IMath
{
    int Sum(int a, int b);
    int Multiply(int a, int b);



}

public interface IComplexMath
{
    int Pow(int a, int b);
    int SqrRoot(int a);
}

public class SimpleMath : IMath
{
    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public int Sum(int a, int b)
    {
        return a + b;
    }
}
