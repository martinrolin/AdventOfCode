using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2025
{

    class Day08 : Helper
    {

       
        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day08.txt");
            var input = allText.Split("\r\n").ToList();

            var list = new List<(long x, long y, long z)>();

            foreach (var line in input)
            {
                var parts = line.Split(",");
                list.Add((long.Parse(parts[0]), long.Parse(parts[1]), long.Parse(parts[2])));                
            }

            List<List<int>> circuits = new List<List<int>>();

            double lastDistance = 0;
            for (int a = 0; a < 1_000_000; a++)
            {
                double min = double.MaxValue;

                int from = -1;
                int to = -1;
                for (var i = 0; i < list.Count - 1; i++)
                {
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        var dist = Math.Sqrt(Math.Pow(list[i].x - list[j].x, 2) + Math.Pow(list[i].y - list[j].y, 2) + Math.Pow(list[i].z - list[j].z, 2));
                        if (dist < min && dist > lastDistance)
                        {
                            min = dist;
                            from = i; ;
                            to = j;
                        }
                    }
                }

                lastDistance = min;

                bool added = false;
                foreach (var circuit in circuits)
                {
                    if (added)
                        break;
                    
                    if (circuit.Contains(from))
                    {
                        bool alreadyAdded = false;
                        foreach (var second in circuits)
                        {
                            if (second.Contains(to) && circuit != second)
                            {
                                alreadyAdded = true;
                                added = true;
                                circuit.AddRange(second);
                                circuits.Remove(second);
                                break;
                            }
                        }
                        if (!alreadyAdded && !circuit.Contains(to))
                        {
                            circuit.Add(to);
                        }
                        added = true;
                    }
                    else if (circuit.Contains(to))
                    {
                        bool alreadyAdded = false;
                        foreach (var second in circuits)
                        {
                            if (second.Contains(from) && circuit != second)
                            {
                                alreadyAdded = true;
                                added = true;
                                circuit.AddRange(second);
                                circuits.Remove(second);
                                break;
                            }
                        }
                        if (!alreadyAdded && !circuit.Contains(from))
                        {
                            circuit.Add(from);
                        }
                        added = true;
                    }

                    if (added)
                        break;
                    
                }

                if (!added)
                {
                    List<int> x = new();
                    x.Add(from);
                    x.Add(to);
                    circuits.Add(x);
                }
                else if (circuits.Count == 1 && circuits[0].Count == list.Count)
                {
                    part2 = list[from].x * list[to].x;
                    break;
                }

                if (a == 999)
                {
                    part1 = circuits.OrderByDescending(x => x.Count).Take(3).Select(x => x.Count).Aggregate(1, (acc, next) => acc * next);
                }

            }
            

            WriteResult(8, part1, part2, Result.twoStars);

        }

    }
}