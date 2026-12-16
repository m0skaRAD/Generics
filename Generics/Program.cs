namespace Generics
{
    internal class Program
    {

        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }



        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
