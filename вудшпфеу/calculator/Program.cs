using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

class Program
{

    static void Main(string[] args)
    {
        Func<double, double, double> calculation = Add;
        calculation += Substract;
        calculation += Multyply;
        calculation += Divide;

        ExecuteAndPrint(10, 5, calculation);
        Console.WriteLine();
        ExecuteAndPrint(8, 2, calculation);

    }
    static void ExecuteAndPrint(double a, double b, Func<double, double, double> operatore)
    {
        Delegate[] delegatee = operatore.GetInvocationList();
        char[] Symvol = { '+', '-', '*', '/' };
        for (int i = 0; i < delegatee.Length; i++)
        {
            Func<double, double, double> func = { Func<double, double, double>, delegatee[i] };
            double result = func(a, b);
            Console.WriteLine($"{a} {Symvol[i]} {b} = {result}");
        }
    }
    public static double Add(double a, double b) =>  a+b;
    public static double Substract(double a, double b) =>   a-b;
    public static double Multyply(double a, double b) =>  a*b;
    public static double Divide(double a, double b) =>   a/b;

}