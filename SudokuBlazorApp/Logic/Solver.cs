using System;
using System.Collections.Generic;

namespace SudokuBlazorApp.Logic
{
    public class Solver
    {
        public static bool Solve(Grid grid)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (grid.GetCell(row, col) == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValidPlacement(grid, num, row, col))
                            {
                                grid.SetCell(row, col, num);
                                if (Solve(grid))
                                    return true;
                                grid.SetCell(row, col, 0);
                            }
                        }
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool IsValidPlacement(Grid grid, int num, int row, int col)
        {
            for (int i = 0; i < 9; i++)
            {
                if (grid.GetCell(row, i) == num || grid.GetCell(i, col) == num)
                    return false;
            }
            int br = row - row % 3;
            int bc = col - col % 3;
            for (int r = br; r < br + 3; r++)
                for (int c = bc; c < bc + 3; c++)
                    if (grid.GetCell(r, c) == num)
                        return false;
            return true;
        }
    }
}
