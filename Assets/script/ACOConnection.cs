using UnityEngine;

public class ACOConnection
{
    public GameObject FromNode;
    public GameObject ToNode;
    public float Distance;
    public float PheromoneLevel;
    public float PathProbability;

    public ACOConnection(
        GameObject from,
        GameObject to,
        float distance,
        float pheromone)
    {
        FromNode = from;
        ToNode = to;
        Distance = distance;
        PheromoneLevel = pheromone;
        PathProbability = 0f;
    }
}
