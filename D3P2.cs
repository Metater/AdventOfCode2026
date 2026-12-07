using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace AdventOfCode2026
{
    internal class D3P2 : DayPart
    {
        public override void Run(string[] lines)
        {
            //Console.WriteLine(lines[0].Length);
            //Console.WriteLine(lines.Length);
            
            // 352404 high

            int height = lines.Length;
            int width = lines[0].Length;

            bool[,] board = new bool[height, width];

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    board[y,x] = lines[y][x] == '#';
                }
            }

            HashSet<ulong> squares = [];

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    if (!board[y, x])
                    {
                        continue;
                    }

                    Coord c = new()
                    {
                        hash = 0,
                        x1 = (byte)x,
                        y1 = (byte)y
                    };

                    for (int i = x + 1; i < lines[y].Length; i++)
                    {
                        if (board[y, i])
                        {
                            c.x2 = (byte)i;
                            c.y2 = (byte)y;
                            Down(board, squares, ref c);
                            //break;
                        }
                    }
                }
            }

            Console.WriteLine(squares.Count);
        }

        private static void Down(bool[,] board, HashSet<ulong> squares, ref Coord c)
        {
            int x = c.x2;
            int y = c.y2;

            for (int i = y + 1; i < board.GetLength(0); i++)
            {
                if (board[i, x])
                {
                    c.x3 = (byte)x;
                    c.y3 = (byte)i;
                    Left(board, squares, ref c);
                    //break;
                }
            }
        }

        private static void Left(bool[,] board, HashSet<ulong> squares, ref Coord c)
        {
            int x = c.x3;
            int y = c.y3;

            for (int i = x - 1; i >= 0 && i < board.GetLength(1); i--)
            {
                if (board[y, i])
                {
                    c.x4 = (byte)i;
                    c.y4 = (byte)y;

                    int height = c.y4 - c.y1;
                    int width = c.x3 - c.x1;

                    if (c.x1 == c.x4 && height == width)
                    {
                        squares.Add(c.hash);
                    }
                }
            }
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct Coord
        {
            [FieldOffset(0)]
            public ulong hash;

            [FieldOffset(0)]
            public byte x1;
            [FieldOffset(1)]
            public byte y1;

            [FieldOffset(2)]
            public byte x2;
            [FieldOffset(3)]
            public byte y2;

            [FieldOffset(4)]
            public byte x3;
            [FieldOffset(5)]
            public byte y3;

            [FieldOffset(6)]
            public byte x4;
            [FieldOffset(7)]
            public byte y4;
        }
    }
}
