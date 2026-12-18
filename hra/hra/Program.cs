namespace hra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] schopnosti = {
                "Smrtící prd",
                "Blok",
                "Útok",
                "Heal"
            };

            int[] hodnoty = {
                400,
                0,
                80,
                14
            };

            int[] maxCooldown = {
                5,
                0,
                1,
                2
            };

            int[] cooldown = new int[schopnosti.Length];

            int hpPlayer = 1000;
            int hpMaxPlayer = 1000;
            
            int hpEnemy = 1500;
            int round = 1;

            VypisBoje(round, hpPlayer, hpMaxPlayer, hpEnemy);
            VypisSchopnosti(schopnosti, maxCooldown);
        }

        static void VypisBoje(int pocetKol, int hpPlayer, int hpMaxPlayer, int hpEnemy)
        {
            Console.WriteLine($" **/** Kolo: {pocetKol} **/**");
            Console.WriteLine($"Player HP: {hpPlayer} / {hpMaxPlayer} | Enemy počet životů: {hpEnemy}");
        }

        static void VypisSchopnosti(string[] schopnosti, int[] MaxCooldown)
        {
            Console.WriteLine("Dostupné schopnosti:");
            for (int i = 0; i < schopnosti.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {schopnosti[i]} | Cooldown: {MaxCooldown[i]}");
            }
        }
    }
}
