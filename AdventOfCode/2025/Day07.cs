using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AdventOfCode._2025
{

    class Day07 : Helper
    {

        private List<char[]> input = null;
        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day07.txt");
            input = allText.Split("\r\n").Select(x => x.ToCharArray()).ToList();

            var sr = 0;
            var sc = 0;
            for (int r = 0; r < input.Count; r++)
            {
                for (int c = 0; c < input[r].Length; c++)
                {
                    if (input[r][c] == 'S')
                    {
                        sr = r;
                        sc = c;
                    }
                }
            }

            var splitted = new HashSet<(int r, int c)>();

            var q = new Queue<(int r, int c)>();
            q.Enqueue((sr, sc));

            while (q.Count > 0)
            {
                var current = q.Dequeue();
                var r = current.r;
                while (r < input.Count - 1)
                {
                    r++;
                    
                    if (input[r][current.c] == '^')
                    {                      
                        if (current.c - 1 >= 0 && !splitted.Contains((r, current.c)))
                            q.Enqueue((r, current.c - 1));
                        if (current.c + 1 < input[r].Length && !splitted.Contains((r, current.c)))
                            q.Enqueue((r, current.c + 1));
                        if (!splitted.Contains((r, current.c)))
                        { 
                            part1++;
                            splitted.Add((r, current.c));
                        }
                            break;

                    }                  
                }                 
            }
            
            part2 = Run(sr, sc, input.Count);

            WriteResult(7, part1, part2, Result.twoStars);

        }

        private Dictionary<(int, int), long> dict = new();

        public long Run(int row, int col, int rows) 
        {
            if (dict.ContainsKey((row, col)))
            {
                return dict[(row, col)];
            }
                
            if (row == rows - 1)
            {
                dict.Add((row, col), 1);
                return 1;
            }

            if (input[row][col] == '.' || input[row][col] == 'S')
            {                
                long r = Run(row + 1, col, rows);
                if (!dict.ContainsKey((row + 1, col)))
                    dict.Add((row + 1, col), r);
                return r;
                
            } else if(input[row][col] == '^')
            {
                
                long l =  Run(row, col - 1, rows);
                if (!dict.ContainsKey((row, col - 1)))
                    dict.Add((row, col - 1), l);                   
                
                long r = Run(row, col + 1, rows);
                if (!dict.ContainsKey((row, col + 1)))
                    dict.Add((row, col + 1), r);

                return l + r;
            }
            return 0;
        }
    }
}