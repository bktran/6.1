namespace _6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

    class House
    {
        Dictionary<string,string> data;
        House next;

        public House(Dictionary<string, string> data, House next)
        {
            this.data = data;
            this.next = null; ;
        }
    }
}
