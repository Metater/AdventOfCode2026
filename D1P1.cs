using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    public class D1P1 : DayPart
    {
        public override void Run(string[] lines)
        {
            int[] ids = lines.Select(x => int.Parse(x)).ToArray();

            Dictionary<int, int> occurances = new();
            for (int i = 0; i < ids.Length; i++)
            {
                int id = ids[i];

                if (occurances.TryGetValue(id, out int value))
                {
                    occurances[id]++;
                }
                else
                {
                    occurances[id] = 1;
                }
            }

            List<KeyValuePair<int, int>> values = occurances.ToList();
            int[] sorted = values.OrderByDescending(x => x.Value).Select(x => x.Key).Take(3).ToArray();
            long multiplicand = 1;
            for (int i = 0; i < sorted.Length; i++)
            {
                multiplicand *= sorted[i];
            }

            Console.WriteLine(multiplicand);
        }
    }
}
