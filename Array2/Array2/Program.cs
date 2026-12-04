namespace Array2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] casy = { 36, 52, 78, 12, 32, 78 };
            //vypise hodnoty pole za sebe s ,
            Console.WriteLine(string.Join(",", casy));

            //vypise pocet prvu pole (napr. 5)
            Console.WriteLine("Počet prvků: " + casy.Length);

            //hledani prvni hodnoty na indexu v Array (vrati jeho pozici/index)
            int hledaneCislo = Array.IndexOf(casy, 32);
            Console.WriteLine("Hledané číslo se nachází na indexu " + hledaneCislo);

            //kopirovani pole
            int[] zaloha = new int[casy.Length];
            Array.Copy(casy, zaloha, casy.Length);
            Console.WriteLine("Zaloha pole: " + string.Join(",", zaloha));

            //vyuzite funkce Array.Sort
            Array.Sort(casy);
            Console.WriteLine("Array.Sort: " + string.Join(",", casy));
            //vyuzite funkce Array.Reverse
            Array.Reverse(casy);
            Console.WriteLine("Array.Reverse: " + string.Join(",", casy));
            //vyuzite funkce Array.Clear
            Array.Clear(casy);
            Console.WriteLine("Array.Clear: " + string.Join(",", casy));
            //vyuzite funkce Array.Resize
            Array.Resize(ref casy, 2);
            Console.WriteLine("Array.Resize: " + string.Join(",", casy));
        }
    }
}
