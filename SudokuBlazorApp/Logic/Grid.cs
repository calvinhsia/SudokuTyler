using System;
using System.Collections.Generic;

namespace SudokuBlazorApp.Logic
{
    public class Grid
    {
        private int[,] cells = new int[9, 9];

        public Grid()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    cells[r, c] = 0;
        }

        public int GetCell(int row, int col) => cells[row, col];
        public void SetCell(int row, int col, int value) => cells[row, col] = value;
        public bool IsSolved(int row, int col) => cells[row, col] != 0;
        public bool IsSolved()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (cells[r, c] == 0)
                        return false;
            return true;
        }
        public Grid Clone()
        {
            var clone = new Grid();
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    clone.cells[r, c] = cells[r, c];
            return clone;
        }
    }
}
