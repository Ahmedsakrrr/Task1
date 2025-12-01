namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           int CarpetSmall, CarpetLarge, NumberCarpetSmall, NumberCarpetLarge;
           double TotalCost,Tax;
            Console.WriteLine("Enter number of carpet small : ");
           NumberCarpetSmall = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter number of carpet large : ");
            NumberCarpetLarge = Convert.ToInt32(Console.ReadLine());
            CarpetSmall = 25;
            CarpetLarge = 35;
            Console.WriteLine($"Price per small room: {CarpetSmall} $");
            Console.WriteLine($"Price per Large room:{CarpetLarge} $");
           TotalCost =(CarpetSmall * 3) + (CarpetLarge * 1);
            Console.WriteLine($"Cost = {TotalCost}");
           Tax = TotalCost * 0.06;
           TotalCost = TotalCost + Tax;
           Console.WriteLine($"TotalCost = {TotalCost} This estimate is valid for 30 days");
        }
    }
}
