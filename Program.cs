namespace temp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] productNames = new string[5];
            double[] productPrices= new double[5];

            for (int i = 0; i < 5; i++) 
            {
                Console.Write($"Enter name of the product {i + 1}: ");
                productNames[i] = Console.ReadLine();
                Console.Write($"Enter the price of that product {i + 1}: ");
                productPrices[i] = Convert.ToDouble(Console.ReadLine());

              
            }
    }
}
