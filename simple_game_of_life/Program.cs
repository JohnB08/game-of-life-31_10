using simple_game_of_life.Models;

namespace simple_game_of_life;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to a simple game of life!");
        Console.WriteLine();
        Console.WriteLine("Please provide the grid size (x,y)\n\t or press anything to continue.");
        var gridSizeInput = Console.ReadLine();
        var x = 0;
        var y = 0;
        while (x == 0 || y == 0)
        {
            if (string.IsNullOrWhiteSpace(gridSizeInput)) break;
            var split = gridSizeInput.Split(',');
            var success = int.TryParse(split[0], out x);
            if (!success)
            {
                Console.WriteLine("Please enter valid grid coordinates (x,y)");
                gridSizeInput = Console.ReadLine();
                continue;
            }
            success = int.TryParse(split[1], out y);
            if (success) continue;
            Console.WriteLine("Please enter valid grid coordinates (x,y)");
            gridSizeInput = Console.ReadLine();
        }
        
        Console.WriteLine("Please write the cells you want to activate.\n\t Format x,y separated by ;\n\t Example: 10,23;14,2;56,89;");
        gridSizeInput = Console.ReadLine();
        var grid = new GameBoard(gridSizeInput, x == 0 ? 10 : x, x == 0 ? 10 : x);
        while (true)
        {
            Console.Clear();
            Console.WriteLine(grid.ToString());
            Thread.Sleep(300);
            grid.Update();
        }
    }
}