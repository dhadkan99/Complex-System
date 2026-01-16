using System.Collections.Generic;
using UnityEngine;

public class ACOTester : MonoBehaviour
{
    public GameObject startNode;
    public int maxPathLength = 20;

    private ACOCON aco;
    private List<ACOConnection> connections = new();
    private List<ACOConnection> route = new();

    void Start()
    {
        aco = new ACOCON();

        GameObject[] waypoints = GameObject.FindGameObjectsWithTag("waypoint");

        foreach (GameObject wp in waypoints)
        {
            var mgr = wp.GetComponent<VisGraphWaypointManager>();
            if (!mgr) continue;

            foreach (VisGraphConnection c in mgr.Connections)
            {
                if (!c.ToNode) continue;

                connections.Add(new ACOConnection(
                    wp,
                    c.ToNode,
                    Vector3.Distance(
                        wp.transform.position,
                        c.ToNode.transform.position),
                    aco.DefaultPheromone
                ));
            }
        }

        route = aco.ACO(
            50,
            25,
            waypoints,
            connections,
            startNode,
            maxPathLength
        );

        ACOAgentController agent = GetComponent<ACOAgentController>();
        if (agent != null && route != null)
        {
            agent.StartDelivery(route);
        }
    }

    void OnDrawGizmos()
    {
        if (route == null) return;

        Gizmos.color = Color.yellow;
        foreach (var c in route)
        {
            if (c.FromNode && c.ToNode)
                Gizmos.DrawLine(
                    c.FromNode.transform.position,
                    c.ToNode.transform.position);
        }
    }
}
