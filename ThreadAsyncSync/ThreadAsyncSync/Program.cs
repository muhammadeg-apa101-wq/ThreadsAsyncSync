namespace ThreadAsyncSync
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread thread1 = new Thread(GetNumbers);
            Thread thread2 = new Thread(GetNumbers2);

            thread1.Start();

            Thread.Sleep(3000);

            thread2.Start();
        }

        public async static Task<string> GetString()
        {

            return "salam";
        }

        public static void GetNumbers()
        {
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine(i);
            }
        }

        public static void GetNumbers2()
        {
            for (int i = 0; i < 200; i++)
            {
                Console.WriteLine(i);
            }
        }

        public static void GetNumbers3()
        {
            for (int i = 0; i < 300; i++)
            {
                Console.WriteLine(i);
            }
        }
    }
}
