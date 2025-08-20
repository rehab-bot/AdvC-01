namespace AdvC_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 9, 5, 14, 55, 23, 80 };
            BubbleSort.Sort(arr);
            foreach (int i in arr)
            {
                Console.Write($" {i}");
                
            }
        }
    }
}
