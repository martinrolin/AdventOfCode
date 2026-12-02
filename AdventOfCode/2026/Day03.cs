using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2026
{

    class Day03 : Helper
    {

        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2026\\day03.txt");
            var input = allText.Split("\r\n").ToList();

            


            WriteResult(3, part1, part2, Result.none);

            }
        }
    }


