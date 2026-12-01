using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2026
{

    class Day01 : Helper
    {

        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2026\\day01.txt");
            var input = allText.Split("\r\n").Select(int.Parse).ToList();
            var ttt = input.GroupBy(x => x);

            part1 = input.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Aggregate(1, (acc, x) => acc * x.Key);
            part2 = input.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Aggregate(1, (acc, x) => acc * x.Key);
            
            WriteResult(1, part1, part2, Result.twoStars);

            }
        }
    }


