using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2025
{

    class Day05 : Helper
    {

        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day05.txt");
            var input = allText.Split("\r\n\r\n").ToList();
            var ranges = new List<(long from , long to)>();

            var x = input[0].Split("\r\n").ToList();
            
            foreach (var r in x)
            {
                var parts = r.Split("-");
                var from = long.Parse(parts[0]);
                var to = long.Parse(parts[1]);
                ranges.Add((from, to));            
            }



            foreach (var i in input[1].Split("\r\n"))
            {
                long num = long.Parse(i);
                bool inAnyRange = false;
                foreach (var r in ranges)
                {
                    if (num >= r.from && num <= r.to)
                    {
                        inAnyRange = true;
                        break;
                    }
                }
                if (inAnyRange)
                {
                    part1++;
                }
               

            }

            // Part 2
            var inputRanges = new List<(long from, long to)>();
            foreach (var line in x)
            {
                var parts = line.Split("-");
                var from = long.Parse(parts[0]);
                var to = long.Parse(parts[1]);
                inputRanges.Add((from, to));
            }

                

            ranges.Clear();
            var range = inputRanges.OrderBy(x => x.from).ToList().Take(1).FirstOrDefault();
            foreach (var next in inputRanges.OrderBy(x => x.from).ToList().Skip(1))
            {
                if (range.to >= next.from)
                {
                    range.to = Math.Max(range.to, next.to);
                }
                else
                {
                    ranges.Add((range.from, range.to));
                    range= next;
                }
            }
            ranges.Add((range.from, range.to));

            foreach (var r in ranges)
            {

                part2 += r.to - r.from + 1;
            }
            
           

            WriteResult(5, part1, part2, Result.twoStars);

        }       
    }

    
}