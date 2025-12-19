using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathfindingTester : MonoBehaviour
{
    [Header("Agent Info")]
    [SerializeField] private string agentName = "SportCar_1";
    public string AgentName => agentName;

    [Header("Pathfinding")]
    private AStarManager aStarManager = new AStarManager();
    private List<GameObject> waypoints = new();
    private List<Connection> path = new();
    public int CurrentTargetIndex => currentTarget;

    [SerializeField] private GameObject start;
    [SerializeField] private GameObject end;

    [Header("Movement")]
    [SerializeField] private float inputSpeed = 15f;
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float deceleration = 12f;

    [Header("Parcels")]
    [SerializeField] private int parcelCount = 4;
    [SerializeField] private GameObject parcelPrefab;
    [SerializeField] private float dropSpacing = 0.5f;
    [SerializeField] private float dropHeight = 2f;
    [SerializeField] private float dropDuration = 0.5f;
    [SerializeField] private float dropDelay = 0.1f;

    private float baseSpeed;
    private float currentSpeed;
    private float targetSpeed;

    private int initialParcelCount;
    private int currentTarget;
    private int moveDirection = 1;

    private bool delivered;
    private bool waitingAtGoal;
    private bool finished;

    private float waitTimer;
    private float totalPathDistance;

    public bool agentMove = true;
    public bool externallyControlled = false;

    private AgentUIData uiData;

    public float CurrentSpeed => currentSpeed;
    public float TotalPathDistance => totalPathDistance;

    void Start()
    {
        baseSpeed = inputSpeed;
        initialParcelCount = parcelCount;
        targetSpeed = baseSpeed;

        uiData = GetComponent<AgentUIData>();
        if (uiData)
        {
            uiData.agentName = agentName;
            uiData.status = "In Progress";
        }

        foreach (GameObject wp in GameObject.FindGameObjectsWithTag("waypoint"))
            if (wp.GetComponent<VisGraphWaypointManager>())
                waypoints.Add(wp);

        foreach (GameObject wp in waypoints)
        {
            var w = wp.GetComponent<VisGraphWaypointManager>();
            foreach (VisGraphConnection c in w.Connections)
                if (c.ToNode)
                    aStarManager.AddConnection(new Connection
                    {
                        FromNode = wp,
                        ToNode = c.ToNode
                    });
        }

        path = aStarManager.PathfindAStar(start, end);
        CalculatePathDistance();
        UpdateSpeed();
    }

    void Update()
    {
        if (finished)
        {
            currentSpeed = 0f;
            targetSpeed = 0f;
            UpdateUI();
            return;
        }

        if (waitingAtGoal)
        {
            currentSpeed = 0f;
            targetSpeed = 0f;

            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waitingAtGoal = false;
                moveDirection = -1;
                currentTarget = path.Count - 1;
                agentMove = true;
                UpdateSpeed();

                if (uiData) uiData.status = "Returning";
            }

            UpdateUI();
            return;
        }

        if (!agentMove || externallyControlled || path == null || path.Count == 0)
        {
            currentSpeed = 0f;
            targetSpeed = 0f;
            UpdateUI();
            return;
        }

        SmoothSpeed();

        Vector3 targetPos = moveDirection > 0
            ? path[currentTarget].ToNode.transform.position
            : path[currentTarget].FromNode.transform.position;

        targetPos.y = transform.position.y;

        Vector3 dir = targetPos - transform.position;
        float dist = dir.magnitude;
        dir.y = 0;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                6f * Time.deltaTime);

        transform.position += dir.normalized * currentSpeed * Time.deltaTime;

        if (dist < 1f)
        {
            currentTarget += moveDirection;

            if (currentTarget >= path.Count && !delivered)
            {
                delivered = true;
                StartCoroutine(DropParcelsAnimated());

                agentMove = false;
                waitingAtGoal = true;
                waitTimer = 0.5f;

                if (uiData) uiData.status = "Delivering";
                UpdateUI();
                return;
            }

            if (currentTarget < 0 && delivered)
            {
                finished = true;
                agentMove = false;
                currentSpeed = 0f;
                targetSpeed = 0f;

                if (uiData) uiData.status = "Completed";
                UpdateUI();
                return;
            }
        }

        UpdateUI();
    }

    IEnumerator DropParcelsAnimated()
    {
        if (!parcelPrefab || parcelCount <= 0) yield break;

        Vector3 basePos = transform.position - transform.right * 1.2f;
        int amount = parcelCount;

        for (int i = 0; i < amount; i++)
        {
            Vector3 dropPos = basePos + (-transform.right * i * dropSpacing);
            GameObject parcel = Instantiate(parcelPrefab, dropPos + Vector3.up * dropHeight, Quaternion.identity);
            StartCoroutine(AnimateParcelDrop(parcel, dropPos));

            yield return new WaitForSeconds(dropDelay);
        }

        parcelCount = 0;
        UpdateSpeed();
    }

    IEnumerator AnimateParcelDrop(GameObject parcel, Vector3 targetPos)
    {
        Vector3 startPos = parcel.transform.position;
        float timer = 0f;

        while (timer < dropDuration)
        {
            timer += Time.deltaTime;
            float t = timer / dropDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            parcel.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        parcel.transform.position = targetPos;

        Rigidbody rb = parcel.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.isKinematic = false;
            rb.AddForce(Vector3.up * 1f, ForceMode.Impulse);
        }
    }

    void SmoothSpeed()
    {
        float rate = targetSpeed > currentSpeed ? acceleration : deceleration;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.deltaTime);
    }

    void UpdateSpeed()
    {
        int dropped = initialParcelCount - parcelCount;
        float modifier = 1f + dropped * 0.1f;
        modifier = Mathf.Clamp(modifier, 0.1f, 1.9f);
        targetSpeed = baseSpeed * modifier;
    }

    public void StopAgent()
    {
        agentMove = false;
        currentSpeed = 0f;
        targetSpeed = 0f;
    }

    public void ResumeAgent()
    {
        agentMove = true;
        UpdateSpeed();
    }

    void CalculatePathDistance()
    {
        totalPathDistance = 0f;
        if (path == null) return;

        foreach (Connection c in path)
            totalPathDistance += Vector3.Distance(
                c.FromNode.transform.position,
                c.ToNode.transform.position);
    }

    void UpdateUI()
    {
        if (!uiData) return;

        uiData.agentName = agentName;
        uiData.speed = currentSpeed;
        uiData.parcels = parcelCount;
        uiData.distance = totalPathDistance;
    }

   void OnDrawGizmos()
{
    if (path == null || path.Count == 0) return;

    Gizmos.color = Color.white;

#if UNITY_EDITOR
    UnityEditor.Handles.color = Color.white;
#endif

    foreach (Connection c in path)
    {
        if (!c.FromNode || !c.ToNode) continue;

        // Draw the line for the path
        Gizmos.DrawLine(c.FromNode.transform.position, c.ToNode.transform.position);

        // Draw spheres at the nodes
        Gizmos.DrawSphere(c.FromNode.transform.position, 0.15f);
        Gizmos.DrawSphere(c.ToNode.transform.position, 0.15f);

#if UNITY_EDITOR
        // Draw waypoint names above the nodes
        UnityEditor.Handles.Label(c.FromNode.transform.position + Vector3.up * 0.5f,
            c.FromNode.name);
        UnityEditor.Handles.Label(c.ToNode.transform.position + Vector3.up * 0.5f,
            c.ToNode.name);
#endif
    }
}


    public Vector3 CurrentTargetPosition()
    {
        if (currentTarget >= 0 && currentTarget < path.Count)
            return path[currentTarget].ToNode.transform.position;
        return transform.position + transform.forward;
    }
}
