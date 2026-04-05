using System;
using System.Collections.Generic;
using Excel = Microsoft.Office.Interop.Excel;

public struct ExcelTableArea
{
    public int Top;
    public int Left;
    public int Bottom;
    public int Right;
}

public static class ExcelTableDetector
{
    private const int MIN_COLUMNS = 2;
    private const int MIN_ROWS = 3;

    public static List<ExcelTableArea> DetectTables(Excel.Worksheet sheet)
    {
        var tables = new List<ExcelTableArea>();

        var used = sheet.UsedRange;
        if (used == null)
            return tables;

        var raw = used.Value2;

        object[,] data;

        if (raw is object[,])
            data = (object[,])raw;
        else
        {
            data = new object[2, 2];
            data[1, 1] = raw;
        }

        int rows = data.GetLength(0);
        int cols = data.GetLength(1);

        int baseRow = used.Row;
        int baseCol = used.Column;

        bool[,] visited = new bool[rows + 1, cols + 1];

        for (int r = 1; r <= rows; r++)
        {
            for (int c = 1; c <= cols; c++)
            {
                if (visited[r, c])
                    continue;

                if (IsEmpty(data[r, c]))
                    continue;

                // check if cell looks like start of a table
                bool hasRight = c < cols && !IsEmpty(data[r, c + 1]);
                bool hasDown = r < rows && !IsEmpty(data[r + 1, c]);

                if (!hasRight && !hasDown)
                    continue;

                int right = ExpandRight(data, r, c, cols);
                int bottom = ExpandDown(data, r, c, right, rows);

                int width = right - c + 1;
                int height = bottom - r + 1;

                if (width < MIN_COLUMNS || height < MIN_ROWS)
                    continue;

                MarkVisited(visited, r, c, bottom, right);

                tables.Add(new ExcelTableArea
                {
                    Top = baseRow + r - 1,
                    Left = baseCol + c - 1,
                    Bottom = baseRow + bottom - 1,
                    Right = baseCol + right - 1
                });
            }
        }

        return tables;
    }

    // ------------------------------------------------
    // Expand horizontally
    // ------------------------------------------------

    private static int ExpandRight(object[,] data, int row, int startCol, int maxCols)
    {
        int col = startCol;

        while (col <= maxCols)
        {
            if (IsEmpty(data[row, col]))
                break;

            col++;
        }

        return col - 1;
    }

    // ------------------------------------------------
    // Expand vertically
    // ------------------------------------------------

    private static int ExpandDown(object[,] data, int startRow, int left, int right, int maxRows)
    {
        int row = startRow + 1;
        int width = right - left + 1;

        while (row <= maxRows)
        {
            int filled = 0;

            for (int c = left; c <= right; c++)
            {
                if (!IsEmpty(data[row, c]))
                    filled++;
            }

            // stop if row mostly empty
            if (filled < width * 0.25)
                break;

            row++;
        }

        return row - 1;
    }

   // ------------------------------------------------

    private static void MarkVisited(bool[,] visited, int top, int left, int bottom, int right)
    {
        for (int r = top; r <= bottom; r++)
            for (int c = left; c <= right; c++)
                visited[r, c] = true;
    }

    private static bool IsEmpty(object v)
    {
        if (v == null)
            return true;

        if (v is string s)
            return string.IsNullOrWhiteSpace(s);

        if (v is double d)
            return false; // numbers are valid data

        string text = v.ToString();

        if (string.IsNullOrWhiteSpace(text))
            return true;

        // catch weird Excel blanks
        if (text == "0" && v.GetType().Name.Contains("Empty"))
            return true;

        return false;
    }
}