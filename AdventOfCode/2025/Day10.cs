using Microsoft.Z3;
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

    class Day10 : Helper
    {

       
        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day10.txt");
            var input = allText.Split("\r\n").ToList();

            foreach (var line in input)
            {
                var pattern = line.Split("] ").First().Replace("[","").Select(x => x == '.' ? false : true).ToList();
                List<bool> current = Enumerable.Repeat(false, pattern.Count).ToList();

                var a = line.Split("] ").Last().Split(" {").First();
                var b = a.Split(" ");

                List<List<int>> buttons = new();

                foreach (var c in b) {
                    buttons.Add(c.Replace("(", "").Replace(")", "").Split(",").Select(x => int.Parse(x)).ToList());             
                }

                PriorityQueue<List<bool>, int> queue = new();
                queue.Enqueue(current, 0);
                bool found = false;
                while (!found && queue.Count > 0)
                {
                    queue.TryDequeue(out List<bool> state, out int priority);

                    foreach (var button in buttons)
                    {
                        List<bool> next = state.ToList();
                        foreach (var index in button)
                        {
                            next[index] = !next[index];
                        }
                        if (next.SequenceEqual(pattern))
                        {
                            part1 += priority + 1;
                            found = true;
                            break;
                        }
                        else
                        {
                            queue.Enqueue(next, priority + 1);
                        }
                    }
                }
            }

            // Z3 PART 2

            foreach (string line in input)
            {
                var a = line.Split("] ").Last().Split(" {").First();
                var btns = a.Split(" ");

                List<List<int>> buttons = new();

                foreach (var c in btns)
                {
                    buttons.Add(c.Replace("(", "").Replace(")", "").Split(",").Select(x => int.Parse(x)).ToList());
                }

                var pattern = line.Split(" {").Last().Replace("}", "").Split(",").Select(x => int.Parse(x)).ToList();


                using (Context ctx = new Context())
                {
                    var opt = ctx.MkOptimize();

                    var variables = new IntExpr[buttons.Count];
                    for (int i = 0; i < buttons.Count; i++)
                    {
                        variables[i] = ctx.MkIntConst($"n{i}");

                        opt.Add(ctx.MkGe(variables[i], ctx.MkInt(0)));
                    }

                    for (int i = 0; i < pattern.Count; i++)
                    {
                        var terms = new List<ArithExpr>();

                        for (int b = 0; b < buttons.Count; b++)
                        {
                            if (buttons[b].Contains(i))
                            {
                                terms.Add(variables[b]);
                            }
                        }

                        if (terms.Count > 0)
                        {
                            ArithExpr buttonSum = ctx.MkAdd(terms.ToArray());
                            opt.Add(ctx.MkEq(buttonSum, ctx.MkInt(pattern[i])));
                        }
                            
                    }

                    var buttonClicks = ctx.MkAdd(variables);
                    var handle = opt.MkMinimize(buttonClicks);

                    if (opt.Check() == Status.SATISFIABLE)
                    {
                        var resultExpr = opt.Model.Evaluate(buttonClicks);

                        if (resultExpr is IntNum intNum)
                        {
                            part2 += intNum.Int64;
                        }
                    }
                }
            }

            // Part 2 brute force
            foreach (var line in input)
            {
                var pattern = line.Split(" {").Last().Replace("}", "").Split(",").Select(x => int.Parse(x)).ToList();

                List<int> current = Enumerable.Repeat(0, pattern.Count).ToList();

                var a = line.Split("] ").Last().Split(" {").First();
                var b = a.Split(" ");

                List<List<int>> buttons = new();

                foreach (var c in b)
                {
                    buttons.Add(c.Replace("(", "").Replace(")", "").Split(",").Select(x => int.Parse(x)).ToList());
                }

                PriorityQueue<int[], int> queue = new();
                //queue.Enqueue(current.ToArray(), 0);
                bool found = false;

                var seen = new HashSet<string>();
                while (!found && queue.Count > 0)
                {
                    queue.TryDequeue(out int[] state, out int priority);

                    foreach (var button in buttons)
                    {
                        int[] next = (int[])state.Clone();

                        bool valid = true;
                        foreach (var index in button)
                        {
                            next[index] = next[index] + 1;
                            if (next[index] > pattern[index])
                            {
                                valid = false;
                                break;
                            }
                        }

                        if(!valid)
                        {
                            continue;
                        }
                        if (next.SequenceEqual(pattern))
                        {
                            part2 += priority + 1;
                            found = true;
                            break;
                        }
                        else
                        {
                            if (!seen.Contains(String.Join("",next)))
                            {
                                seen.Add(String.Join("", next));
                                queue.Enqueue(next, priority + 1);
                            }

                            
                        }
                    }
                }                
            }

            WriteResult(10, part1, part2, Result.twoStars);

        }

    }
}