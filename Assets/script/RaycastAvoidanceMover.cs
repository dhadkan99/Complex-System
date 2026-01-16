using UnityEngine;

public class RaycastAvoidanceMover : MonoBehaviour
{
    private PathfindingTester self;
    private ACOAgentController aco;
    private AgentUIData selfUI;
   

    public float frontRayDistance = 6f;
    public float backRayDistance = 4f;
    public float sideRayDistance = 5f;

    public float sideOffset = 2f;
    public float sideMoveSpeed = 4f;
    public float returnSpeed = 4f;
    public float waitTime = 3f;

    private enum State { Idle, SideStep, Waiting, Returning }
    private State state = State.Idle;

    private Vector3 lanePos;
    private Vector3 sidePos;
    private float timer;

    private string avoidedAgentName = "";

    void Start()
   {
    self = GetComponent<PathfindingTester>();
    aco = GetComponent<ACOAgentController>();
    selfUI = GetComponent<AgentUIData>();
}
    void Update()
    {
        switch (state)
        {
            case State.Idle:
                Detect();
                break;

            case State.SideStep:
                MoveSide();
                break;

            case State.Waiting:
                Wait();
                break;

            case State.Returning:
                ReturnToLane();
                break;
        }
    }

    void Detect()
    {
        if (self && self.externallyControlled) return;

        Vector3 origin = transform.position + Vector3.up * 0.4f;

        if (CheckRay(origin, transform.forward, frontRayDistance)) return;
        if (CheckRay(origin, -transform.forward, backRayDistance)) return;

        if (CheckRay(origin, transform.forward + transform.right * 0.5f, sideRayDistance)) return;
        if (CheckRay(origin, transform.forward - transform.right * 0.5f, sideRayDistance)) return;

        if (CheckRay(origin, -transform.forward + transform.right * 0.5f, backRayDistance)) return;
        if (CheckRay(origin, -transform.forward - transform.right * 0.5f, backRayDistance)) return;
    }

    bool CheckRay(Vector3 origin, Vector3 direction, float distance)
    {
        RaycastHit hit;

        if (!Physics.Raycast(origin, direction.normalized, out hit, distance))
            return false;

        AgentUIData otherUI = hit.collider.GetComponent<AgentUIData>();
        if (!otherUI || otherUI == selfUI)
            return false;

        ACOAgentController otherACO = hit.collider.GetComponent<ACOAgentController>();
        if (!otherACO || !aco)
            return false;

        float selfSpeed = aco.GetCurrentSpeed();
        float otherSpeed = otherACO.GetCurrentSpeed();

        if (selfSpeed >= otherSpeed)
            return false;

        avoidedAgentName = otherUI.agentName;
        StartAvoid(direction);
        return true;
    }

    void StartAvoid(Vector3 hitDirection)
    {
    state = State.SideStep;

    if (self) self.externallyControlled = true;
    if (aco) aco.enabled = false;
    if (self) self.enabled = false;

    lanePos = transform.position;

    Vector3 sideDir = Vector3.Cross(Vector3.up, hitDirection).normalized;
    sidePos = lanePos + sideDir * sideOffset;

    if (selfUI) selfUI.status = "Avoiding";

    FindObjectOfType<LiveStatusGUI>()
        ?.SetCollisionMessage($"{selfUI.agentName} Avoided the collision with   {avoidedAgentName}");
}

    void MoveSide()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            sidePos,
            sideMoveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, sidePos) < 0.05f)
        {
            timer = waitTime;
            state = State.Waiting;
        }
    }

    void Wait()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            state = State.Returning;
    }

    void ReturnToLane()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            lanePos,
            returnSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, lanePos) < 0.05f)
        {
            if (self) self.externallyControlled = false;
            if (aco) aco.enabled = true;
            if (self) self.enabled = true;

            if (selfUI) selfUI.status = "In Progress";
            state = State.Idle;
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Vector3 origin = transform.position + Vector3.up * 0.4f;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + transform.forward * frontRayDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(origin, origin - transform.forward * backRayDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + (transform.forward + transform.right * 0.5f).normalized * sideRayDistance);
        Gizmos.DrawLine(origin, origin + (transform.forward - transform.right * 0.5f).normalized * sideRayDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + (-transform.forward + transform.right * 0.5f).normalized * backRayDistance);
        Gizmos.DrawLine(origin, origin + (-transform.forward - transform.right * 0.5f).normalized * backRayDistance);
    }
}
