using System.Runtime.InteropServices;

namespace simple_game_of_life.Models;

public record Cell(int X, int Y, int Neighbours, int State)
{
    public int NextState()
    {
        return State switch
        {
            1 when Neighbours is 2 or 3 => 1,
            0 when Neighbours is 3 => 1,
            _ => 0
        };
    }
}