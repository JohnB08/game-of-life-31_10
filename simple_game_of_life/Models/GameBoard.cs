using System.Text;

namespace simple_game_of_life.Models;

public class GameBoard
{
    private Cell[,] Cells { get; }

    private Cell SetNeighboursForCell(Cell cell)
    {
        var neighbours = 0;
        if (cell.Y+1 < Cells.GetLength(1) && cell.Y+1 >= 0 && Cells[cell.X, cell.Y+1].State == 1) neighbours++;
        if (cell.X+1 < Cells.GetLength(0) && cell.X+1 >= 0 && Cells[cell.X+1, cell.Y].State == 1) neighbours++;
        if (cell.X-1 < Cells.GetLength(0) && cell.X-1 >= 0 && Cells[cell.X-1, cell.Y].State == 1) neighbours++;
        if (cell.Y-1 < Cells.GetLength(1) && cell.Y-1 >= 0 && Cells[cell.X, cell.Y-1].State == 1) neighbours++;
        if (cell.Y+1 < Cells.GetLength(1) && cell.Y+1 >= 0 && cell.X+1 < Cells.GetLength(0) && cell.X+1 >= 0 && Cells[cell.X+1, cell.Y+1].State == 1) neighbours++;
        if (cell.Y-1 < Cells.GetLength(1) && cell.Y-1 >= 0 && cell.X+1 < Cells.GetLength(0) && cell.X+1 >= 0 &&Cells[cell.X+1, cell.Y-1].State == 1) neighbours++;
        if (cell.Y+1 < Cells.GetLength(1) && cell.Y+1 >= 0 && cell.X-1 < Cells.GetLength(0) && cell.X-1 >= 0 && Cells[cell.X-1, cell.Y+1].State == 1) neighbours++;
        if (cell.Y-1 < Cells.GetLength(1) && cell.Y-1 >= 0 && cell.X-1 < Cells.GetLength(0) && cell.X-1 >= 0 && Cells[cell.X-1, cell.Y-1].State == 1) neighbours++;
        return cell with { Neighbours = neighbours };
    }

    public override string ToString()
    {
        var stringBuilder = new StringBuilder();
        var rows = Cells.GetLength(0);
        var columns = Cells.GetLength(1);
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                stringBuilder.Append(Cells[row, column].State == 1 ? 'X' : '_');
            }
            stringBuilder.AppendLine();
        }
        return stringBuilder.ToString();
    }

    public GameBoard(ReadOnlySpan<char> activeCells,int rows, int columns)
    {
        Cells = new Cell[rows, columns];
        var cellRanges = activeCells.Split(';');
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                Cells[i, j] = new Cell(i, j, 0, State: 0);
            }
        }

        foreach (var range in cellRanges)
        {
            var coords = activeCells[range];
            var indexOfComma =  coords.IndexOf(',');
            if (indexOfComma == -1) continue;
            var charX = coords[..indexOfComma];
            var charY = coords[(indexOfComma + 1)..];
            if (!int.TryParse(charX, out var xValue))
                throw new ArgumentException($"{charX} is not a valid integer value");
            if (xValue < 0 || xValue > Cells.GetLength(0))
                throw new IndexOutOfRangeException($"{xValue} is not a valid Coordinate of the cell grid");
            if (!int.TryParse(charY, out var yValue))
                throw new ArgumentException($"{charY} is not a valid integer value");
            if (yValue < 0 || yValue > Cells.GetLength(1))
                throw new IndexOutOfRangeException($"{yValue} is not a valid Coordinate of the cell grid");
            Cells[xValue,yValue] = Cells[xValue, yValue] with {State = 1};
        }

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                Cells[row, column] = SetNeighboursForCell(Cells[row, column]);
            }
        }
    }

    public void Update()
    {
        for (var i = 0; i < Cells.GetLength(0); i++)
        {
            for (var j = 0; j < Cells.GetLength(1); j++)
            {
                Cells[i,j] = Cells[i, j] with {State = Cells[i,j].NextState()};
            }
        }

        for (var i = 0; i < Cells.GetLength(0); i++)
        {
            for (var j = 0; j < Cells.GetLength(1); j++)
            {
                Cells[i,j] = SetNeighboursForCell(Cells[i,j]);
            }
        }
    }
}