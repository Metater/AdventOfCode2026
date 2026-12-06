using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    public class D2P1 : DayPart
    {
        public override void Run(string[] lines)
        {
            string input = lines[0];

            int position = 0; // red
            // red, orange, yellow, green, blue, violet
            // 6

            for (int i = 0; i < input.Length;)
            {
                char c = input[i++];
                int index = ToIndex(c);

                position++;
                while (position % 6 != index)
                {
                    position++;
                }
            }

            Console.WriteLine(position);
        }

        private static int ToIndex(char color)
        {
            switch (color)
            {
                case 'r':
                    return 0;
                case 'o':
                    return 1;
                case 'y':
                    return 2;
                case 'g':
                    return 3;
                case 'b':
                    return 4;
                case 'v':
                    return 5;
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
