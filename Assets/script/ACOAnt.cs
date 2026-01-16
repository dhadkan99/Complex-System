using System.Collections.Generic;
using UnityEngine;

public class ACOAnt
{
    public GameObject StartNode;
    public float AntTourLength;

    private List<ACOConnection> travelledConnections = new();

    public List<ACOConnection> AntTravelledConnections => travelledConnections;

    public ACOAnt()
    {
        AntTourLength = 0f;
    }

    public void AddTravelledConnection(ACOConnection connection)
    {
        travelledConnections.Add(connection);
    }

    public void AddAntTourLength(float length)
    {
        AntTourLength += length;
    }
}
