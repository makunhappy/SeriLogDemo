namespace SeriLogDemo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Logger.Instance("One").Info("test info");
            Logger.Instance("One").Error("test error");
            LoggerHelper.Flush();
            Thread.Sleep(10);//不然不创建文件
            Console.WriteLine("Hello, World!");
        }
    }
}