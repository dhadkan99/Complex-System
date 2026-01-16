using System.Collections.Generic;
using UnityEngine;

public class PathfindingTester : MonoBehaviour
{
    [SerializeField] private GameObject startNode;

    private AStarManager aStarManager = new AStarManager();
    private List<GameObject> waypoints = new();
    private List<Connection> path = new();

    private float currentSpeed;
    private float targetSpeed;
    private int currentTarget;

    public bool externallyControlled = false;
    private bool finished;

    private AgentUIData uiData;
    private float totalPathDistance;

    [SerializeField] private float acceleration = 10f;

    private float timeElapsed;
    private Vector3 lastPosition;

    void Awake()
    {
        enabled = false;
        uiData = GetComponent<AgentUIData>();
        BuildGraph();
    }

    void BuildGraph()
    {
        waypoints.Clear();
        aStarManager = new AStarManager();

        foreach (GameObject wp in GameObject.FindGameObjectsWithTag("waypoint"))
            if (wp.GetComponent<VisGraphWaypointManager>())
                waypoints.Add(wp);

        foreach (GameObject wp in waypoints)
        {
            var w = wp.GetComponent<VisGraphWaypointManager>();
            foreach (VisGraphConnection c in w.Connections)
            {
                if (c.ToNode)
                {
                    aStarManager.AddConnection(new Connection
                    {
                        FromNode = wp,
                        ToNode = c.ToNode
                    });
                }
            }
        }
    }

    public void EnableReturnPath(float inheritedSpeed)
    {
        if (!startNode) return;

        enabled = true;
        externallyControlled = false;
        finished = false;

        currentSpeed = 0f;
        targetSpeed = inheritedSpeed;

        GameObject currentNode = FindClosestWaypoint();
        path = aStarManager.PathfindAStar(currentNode, startNode);
        currentTarget = 0;

        CalculatePathDistance();

        timeElapsed = 0f;
        lastPosition = transform.position;

        if (uiData)
            uiData.status = "Returning (A*)";
    }

    void Update()
    {
        if (finished || externallyControlled || path == null || path.Count == 0)
            return;

        timeElapsed += Time.deltaTime;

        float frameDist = Vector3.Distance(transform.position, lastPosition);
        uiData.distance += frameDist;
        lastPosition = transform.position;

        uiData.timeElapsed = timeElapsed;

        Vector3 targetPos = path[currentTarget].ToNode.transform.position;
        targetPos.y = transform.position.y;

        Vector3 dir = targetPos - transform.position;
        float dist = dir.magnitude;

        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                6f * Time.deltaTime
            );
        }

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime
        );

        transform.position += dir.normalized * currentSpeed * Time.deltaTime;

        if (dist < 0.7f)
        {
            currentTarget++;

            if (currentTarget >= path.Count)
            {
                finished = true;
                currentSpeed = 0f;

                if (uiData)
                    uiData.status = "Completed";
            }
        }

        UpdateUI();
    }

    GameObject FindClosestWaypoint()
    {
        GameObject closest = null;
        float min = Mathf.Infinity;

        foreach (var wp in waypoints)
        {
            float d = Vector3.Distance(transform.position, wp.transform.position);
            if (d < min)
            {
                min = d;
                closest = wp;
            }
        }
        return closest;
    }

    void CalculatePathDistance()
    {
        totalPathDistance = 0f;
        foreach (Connection c in path)
        {
            totalPathDistance += Vector3.Distance(
                c.FromNode.transform.position,
                c.ToNode.transform.position
            );
        }
    }

    void UpdateUI()
    {
        if (!uiData) return;

        uiData.speed = currentSpeed;
        uiData.parcels = 0;
    }

    void OnDrawGizmos()
    {
        if (path == null) return;

        Gizmos.color = Color.green;
        foreach (Connection c in path)
        {
            if (c.FromNode && c.ToNode)
                Gizmos.DrawLine(
                    c.FromNode.transform.position,
                    c.ToNode.transform.position
                );
        }
    }
}
