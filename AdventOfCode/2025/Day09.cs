using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace AdventOfCode._2025
{

    class Day09 : Helper
    {

       
        public void Solve()
        {
            long part1 = 0;
            long part2 = 0;
            string allText = File.ReadAllText("Input\\2025\\day09.txt");
            var input = allText.Split("\r\n").ToList();

            var list = new List<(long x, long y)>();

            foreach (var line in input)
            {
                var x = line.Split(',')[0];
                var y = line.Split(',')[1];

                list.Add((long.Parse(x), long.Parse(y)));
            }

            
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    long dx = Math.Abs(list[i].x - list[j].x) + 1;
                    long dy = Math.Abs(list[i].y - list[j].y) + 1;
                    long area = dx * dy;
                    if (area > part1)
                    {
                        part1 = area;
                    }
                }

            }


            // Part 2

            var coords = new List<Coordinate>();
            foreach (var l in input)
            {
                var split = l.Split(',');
                coords.Add(new Coordinate(int.Parse(split[0]), int.Parse(split[1])));
            }

            coords.Add(coords[0]);

            var res = 0L;
            var factory = new GeometryFactory();
            var poly = factory.CreatePolygon(coords.ToArray());

            for (var i = 0; i < coords.Count - 1; i++)
            {
                var a = coords[i];
                for (var j = 0; j < coords.Count - 1; j++)
                {
                    if (i == j) continue;
                    var b = coords[j];
                    var envelope = new Envelope(a, b);
                    var subset = factory.ToGeometry(envelope);
                    if (subset.Within(poly))
                    {
                        var area = (Math.Abs(b.X - a.X) + 1) * (Math.Abs(b.Y - a.Y) + 1);
                        if (area > res) res = Convert.ToInt64(area);
                    }
                }
            }

            part2 = res;

            WriteResult(9, part1, part2, Result.twoStars);

        }

    }
}