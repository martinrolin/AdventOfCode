using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode._2025
{

    class Day12 : Helper
    {


        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day12.txt");
            var input = allText.Split("\r\n\r\n").ToList();
            List<int> list= new();
            
            foreach (var present in input.SkipLast(1))
            {
                list.Add(present.Where(x => x == '#').Count());

            }


            // Presents
            foreach (var line in input.Last().Split("\r\n"))
            {
                var parts = line.Split(": ");

                var presents = parts.Last().Split(" ").Select(int.Parse).ToList();

                var size = 0;
                for (int i = 0; i < presents.Count; i++)
                {
                    size += presents[i] * list[i];
                }

                var dims = parts.First().Split("x").Select(int.Parse).ToList();

                Console.WriteLine("presentsize= " + size + " totalsize= " + (dims.First() * dims.Last())+ "     diff= " + ((dims.First() * dims.Last()) - size));
                if (dims.First() * dims.Last() > size)
                    {
                    part1++;
                }

            }

           


            WriteResult(12, part1, part2, Result.none);

        }

    }
}