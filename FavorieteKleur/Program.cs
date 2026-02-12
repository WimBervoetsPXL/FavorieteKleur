namespace FavorieteKleur
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Wat is je naam?");
            Console.WriteLine("---------------");
            string name = Console.ReadLine();
            Console.WriteLine("Wat is je favoriete kleur?");
            string color = Console.ReadLine();

            Console.WriteLine($"Leuk om je te leren kennen, {name}! {color} is een mooie kleur.");


        }
    }
}
