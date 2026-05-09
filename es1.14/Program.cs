namespace es1._14
{
    internal class Program
    {
        static bool _fermatiAdesso;
        static void Main(string[] args)
        {
            Thread t1 = new Thread(Worker);
            t1.Start();
            Thread.Sleep(1000);
            _fermatiAdesso = true;
            t1.Join();
            Console.WriteLine("Finito");
        }
        public static void Worker()
        {
            int count = 0;
            while (!_fermatiAdesso)
            {
                Console.WriteLine(count);
                count++;
                Thread.Sleep(200);
            }
        }
    }
}
