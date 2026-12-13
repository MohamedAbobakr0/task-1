namespace Task
{
    internal class Program
    {
        static void Main(string[] args)
            
        {

            const double TAXES = 0.06;
            int small = 25;
            int large = 35;
            int small_num;
            int large_num;


            Console.WriteLine("Small Carpit Price = $25");
            Console.WriteLine("Large Carpit Price = $35");



            Console.Write("Enter Small Carpet : ");
            small_num = int.Parse(Console.ReadLine());

            Console.Write("Enter large Carpet : ");
            large_num = int.Parse(Console.ReadLine());


            double cost = (small * small_num) + (large * large_num);
            Console.WriteLine($"cost = {cost:C}");

            double taxes = (TAXES * cost);
            Console.WriteLine($"taxes = {taxes :C}");

            double total = (taxes + cost);
            Console.WriteLine($"total = {total :C}");

        }
    }
}