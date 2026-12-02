using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2026
{

    class Day02 : Helper
    {

        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2026\\day02.txt");
            var input = allText.ToList();

            var pattern = new List<char> { 'r', 'o', 'y', 'g', 'b', 'v' };
                                      // /     0    1    2    3    4    5

            int index = 0;

            foreach (var item in input)
            {
                if (item == pattern[index])
                {
                    part1 += 6;
                }
                else
                {
                    var next = pattern.IndexOf(item);
                    var current = pattern.IndexOf(pattern[index]);

                    if (next > current)
                    {
                        part1 += next - current;
                    }
                    else
                    {
                        part1 += 6 - (current-next);
                    }
                    
                }
                index = pattern.IndexOf(item);
            }

            
            var counted = input.CountBy(x => x).ToDictionary();

            part2 += 6 * counted['r'];
            part2 += 6 * (counted['v'] - 1) + 5;
            part2 += 6 * (counted['g'] - 1) + 4;
            part2 += 6 * (counted['o'] - 1) + 5;
            part2 += 6 * (counted['y'] - 1) + 5;


            WriteResult(2, part1, part2, Result.twoStars);

            }
        }
    }


