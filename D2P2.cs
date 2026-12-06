using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    public class D2P2 : DayPart
    {
        public override void Run(string[] lines)
        {
            string input = lines[0];

            Dictionary<char, int> counts = [];
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (counts.TryGetValue(c, out _))
                {
                    counts[c]++;
                }
                else
                {
                    counts[c] = 1;
                }
            }

            int position = 0;

            bool TryTake(char waypoint)
            {
                if (counts.TryGetValue(waypoint, out int value) && value > 0)
                {
                    counts[waypoint]--;
                    return true;
                }
                return false;
            }

            StringBuilder program = new();

            while (counts.Any(x => x.Value > 0))
            {
                int r = position % 6;

                char optimal = ToColor(position);
                //Console.WriteLine("optimal: " + optimal);
                int o = 1;
                while (!TryTake(optimal))
                {
                    optimal = ToColor(position - o);
                    o++;
                }

                //Console.WriteLine("chose: " + optimal);


                program.Append(optimal);

                position++;
                while (position % 6 != ToIndex(optimal))
                {
                    position++;
                }

                //Console.WriteLine(position);
            }

            //Console.WriteLine(program.ToString());

            Console.WriteLine(position);
        }

        private static int GetTravelDistance(string program, int position = 0)
        {
            //int position = 0; // red
            // red, orange, yellow, green, blue, violet
            // 6

            for (int i = 0; i < program.Length;)
            {
                char c = program[i++];
                int index = ToIndex(c);

                position++;
                while (position % 6 != index)
                {
                    position++;
                }
            }

            return position;
        }

        private static char ToColor(int index)
        {
            return (index % 6) switch
            {
                0 => 'r',
                1 => 'o',
                2 => 'y',
                3 => 'g',
                4 => 'b',
                5 => 'v',
                _ => throw new NotImplementedException(),
            };
        }

        private static int ToIndex(char color)
        {
            return color switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new NotImplementedException(),
            };
        }
    }
}
