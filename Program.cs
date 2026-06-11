using System;

class Dado
{
    // Constantes para los límites del dado
    private const int ValorMinimo = 1;
    private const int ValorMaximo = 6;

    // Generador de números aleatorios compartido (static para evitar repetición de semillas)
    private static readonly Random random = new Random();

    // Propiedad de solo lectura externa
    public int Valor { get; private set; }

    // Constructor: inicializa en valor mínimo
    public Dado()
    {
        Valor = ValorMinimo;
    }

    // Lanza el dado y actualiza el valor
    public void Tirar()
    {
        Valor = random.Next(ValorMinimo, ValorMaximo + 1);
    }

    // Representación en texto del dado
    public override string ToString()
    {
        return $"[{Valor}]";
    }
}

class JuegoDeDados
{
    private const int CantidadDados = 3;
    private const int UmbralVictoria = 10; // suma debe ser mayor a este valor para ganar

    private readonly Dado[] dados;

    public JuegoDeDados()
    {
        dados = new Dado[CantidadDados];
        for (int i = 0; i < CantidadDados; i++)
            dados[i] = new Dado();
    }

    public void Jugar()
    {
        Console.WriteLine("══════════════════════════════");
        Console.WriteLine("        🎲 LANZANDO DADOS");
        Console.WriteLine("══════════════════════════════");

        // Tirar todos los dados
        foreach (var dado in dados)
            dado.Tirar();

        // Mostrar resultado de cada dado
        int suma = 0;
        for (int i = 0; i < dados.Length; i++)
        {
            Console.WriteLine($"  Dado {i + 1}: {dados[i]}");
            suma += dados[i].Valor;
        }

        Console.WriteLine("──────────────────────────────");
        Console.WriteLine($"  Suma total : {suma}");
        Console.WriteLine($"  Condición  : suma > {UmbralVictoria}");
        Console.WriteLine("──────────────────────────────");

        if (suma > UmbralVictoria)
            Console.WriteLine("  ✅ ¡GANÓ!");
        else
            Console.WriteLine("  ❌ Perdió. ¡Suerte la próxima!");

        Console.WriteLine("══════════════════════════════\n");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== JUEGO DE DADOS ===\n");

        JuegoDeDados juego = new JuegoDeDados();

        // Permite jugar múltiples rondas
        while (true)
        {
            juego.Jugar();
            Console.Write("¿Jugar de nuevo? (s/n): ");
            string respuesta = Console.ReadLine()?.Trim().ToLower();
            Console.WriteLine();

            if (respuesta != "s")
                break;
        }

        Console.WriteLine("¡Gracias por jugar! Presione una tecla para salir...");
        Console.ReadKey();
    }
}
