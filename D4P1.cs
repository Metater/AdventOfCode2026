using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026
{
    public class D4P1 : DayPart
    {
        private readonly static StringBuilder sb = new();

        public override void Run(string[] lines)
        {
            Console.WriteLine(GetMinInstructions("rgbrgbrgbr"));
        }

        private static int GetMinInstructions(string barcode)
        {
            for (int i = barcode.Length - 1; i >= 1; i--)
            {
                sb.Clear();

                int instructions = 1;
                string code = barcode.Substring(0, i);
                while (sb.Length < barcode.Length)
                {
                    sb.Append(code);
                    instructions++;
                }

                bool match = true;
                for (int j = 0; j < barcode.Length; j++)
                {
                    if (barcode[j] != sb[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    Console.WriteLine(code);
                    return instructions;
                }
            }

            return barcode.Length;
        }
    }
}
