namespace _0317_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1 = new Test();

            std1.MyMid = 92;
            std1.MyFinal = 78;

            Console.WriteLine("期中考 " + std1.MyMid.ToString());
            Console.WriteLine("期中考 " + std1.MyFinal.ToString());
        }
    }
}
