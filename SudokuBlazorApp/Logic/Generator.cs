using System;
using System.Collections.Generic;

namespace SudokuBlazorApp.Logic
{
    public class Generator
    {
        private static Random rng = new Random();

        public static Grid GenerateSolvedGrid()
        {
            var grid = new Grid();
            FillGrid(grid, 0, 0);
            return grid;
        }

        private static bool FillGrid(Grid grid, int row, int col)
        {
            if (row == 9) return true;
            int nextRow = col == 8 ? row + 1 : row;
            int nextCol = (col + 1) % 9;
            var nums = new List<int>(Enumerable.Range(1, 9));
            Shuffle(nums);
            foreach (var num in nums)
            {
                if (IsValidPlacement(grid, num, row, col))
                {
                    grid.SetCell(row, col, num);
                    if (FillGrid(grid, nextRow, nextCol))
                        return true;
                    grid.SetCell(row, col, 0);
                }
            }
            return false;
        }

        private static void Shuffle(List<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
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
