using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ACOCON
{
    public float Alpha = 0.0f;
    public float Beta = 0.0001f;
    public float Q = 0.0006f;
    public float EvaporationFactor = 0.5f;

    private float defaultPheromone = 1.0f;
    public float DefaultPheromone => defaultPheromone;

    private List<ACOAnt> Ants = new();

    public List<ACOConnection> ACO(
        int Iterations,
        int AntCount,
        GameObject[] Waypoints,
        List<ACOConnection> Connections,
        GameObject StartNode,
        int MaxPathLength)
    {
        if (!StartNode) return null;

        for (int iter = 0; iter < Iterations; iter++)
        {
            Ants.Clear();

            for (int a = 0; a < AntCount; a++)
            {
                ACOAnt ant = new ACOAnt();
                GameObject current = Waypoints[Random.Range(0, Waypoints.Length)];
                ant.StartNode = current;

                List<GameObject> visited = new();

                while (visited.Count < Waypoints.Length)
                {
                    var options = Connections
                        .Where(c => c.FromNode == current && !visited.Contains(c.ToNode))
                        .ToList();

                    if (options.Count == 0) break;

                    float sum = 0f;
                    foreach (var c in options)
                        sum += Mathf.Pow(c.PheromoneLevel, Alpha) *
                               Mathf.Pow(1f / c.Distance, Beta);

                    foreach (var c in options)
                    {
                        c.PathProbability =
                            (Mathf.Pow(c.PheromoneLevel, Alpha) *
                             Mathf.Pow(1f / c.Distance, Beta)) / sum;
                    }

                    var best = options.OrderByDescending(c => c.PathProbability).First();

                    visited.Add(current);
                    ant.AddTravelledConnection(best);
                    ant.AddAntTourLength(best.Distance);
                    current = best.ToNode;
                }

                Ants.Add(ant);
            }

            var bestAnts = Ants.OrderBy(a => a.AntTourLength).Take(3);

            foreach (var c in Connections)
            {
                float delta = 0f;
                foreach (var ant in bestAnts)
                    if (ant.AntTravelledConnections.Contains(c))
                        delta += Q / ant.AntTourLength;

                c.PheromoneLevel =
                    (1 - EvaporationFactor) * c.PheromoneLevel + delta;

                c.PathProbability = 0f;
            }
        }

        return GenerateRoute(StartNode, MaxPathLength, Connections);
    }

    private List<ACOConnection> GenerateRoute(
        GameObject start,
        int maxPath,
        List<ACOConnection> connections)
    {
        List<ACOConnection> route = new();
        GameObject current = start;
        int count = 0;

        while (current && count < maxPath)
        {
            var next = connections
                .Where(c => c.FromNode == current)
                .OrderByDescending(c => c.PheromoneLevel)
                .FirstOrDefault();

            if (next == null) break;

            route.Add(next);
            current = next.ToNode;
            count++;
        }

        return route;
    }
}
