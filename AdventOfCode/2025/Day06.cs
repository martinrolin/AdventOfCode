using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2025
{

    class Day06 : Helper
    {

        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day06.txt");
            var input = allText.Split("\r\n").ToArray();


            var list = new List<long>();
            var operation = new List<string>();
            var total = new List<long>();
            foreach (var line in input)
            {
                foreach (var s in line.Split(" "))
                {
                    if (s.StartsWith("*") || s.StartsWith("+"))
                    {
                        operation.Add(s);
                    }
                    else if (long.TryParse(s, out long n)) { 
                        list.Add(n); 
                    }
                        
                }
            }

            for (int i = 0; i < operation.Count; i++)
            {
                var j = i;
                long t = 0;
                if (operation[i] == "*")
                    t = 1;
                while (j < list.Count)
                {
                    if (operation[i] == "*")
                        t *= list[j];
                    else
                        t += list[j];

                    j += operation.Count;
                }
                total.Add(t);
            }
            part1 = total.Sum();




            // Part 2
            var data = allText.Split("\r\n").Select(x => x.ToCharArray()).ToArray();
            var index = 0;
            while(index < data[0].Length)
            {
                var op = data[data.Length - 1][index];
               // data[data.Length - 1][index] = ' ';
                var nextindex = data[data.Length - 1].ToList().FindIndex(index + 1, x => x != ' ');
                if (nextindex == -1)
                    nextindex = data[0].Length + 1;

                long t = 0;
                if (op == '*')
                    t = 1;

                for (int i = index; i < nextindex-1; i++)
                {
                    var number = "";
                    for (int j = 0; j < data.Length - 1; j++)
                    {
                        number += data[j][i];
                    }
                    if (op == '*')
                        t *= long.Parse(number);
                    else
                        t += long.Parse(number);

                }
                part2 += t;
                index = nextindex;
            }

            WriteResult(6, part1, part2, Result.none);

        }       
    }
}