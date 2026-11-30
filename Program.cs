// See https://aka.ms/new-console-template for more information
using Cuy_Lomeli_Hotfix;

Console.WriteLine("Hello, World!");

namespace PraticaOfix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personaje personaje = new Personaje
            {
                Nombre = "Nala",
                vida = 7,
                Ataque = 6,
                Defensa = 23,
                Nivel = 119
            };

            Console.WriteLine($"Nombre: {personaje.Nombre}");
            Console.WriteLine($"Vida: {personaje.vida}");
            Console.WriteLine($"Ataque: {personaje.Ataque}");
            Console.WriteLine($"Defensa: {personaje.Defensa}");
            Console.WriteLine($"Nivel: {personaje.Nivel}");
        }
    }
}