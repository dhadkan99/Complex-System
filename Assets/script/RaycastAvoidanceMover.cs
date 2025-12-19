using UnityEngine;

public class RaycastAvoidanceMover : MonoBehaviour
{
    private PathfindingTester self;
    private AgentUIData selfUI;
    private SimpleUIUpdater tableUI;

    public float rayDistance = 6f;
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
        selfUI = GetComponent<AgentUIData>();
        tableUI = FindObjectOfType<SimpleUIUpdater>();
    }

    void Update()
    {
        switch (state)
        {
            case State.Idle: Detect(); break;
            case State.SideStep: MoveSide(); break;
            case State.Waiting: Wait(); break;
            case State.Returning: ReturnToLane(); break;
        }
    }

    void Detect()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 0.4f,
            transform.forward, out hit, rayDistance))
        {
            AgentUIData other = hit.collider.GetComponent<AgentUIData>();
            if (other && other != selfUI)
            {
                avoidedAgentName = other.agentName;
                StartAvoid();
            }
        }
    }

    void StartAvoid()
    {
        state = State.SideStep;
        self.externallyControlled = true;
        self.StopAgent();

        lanePos = transform.position;
        sidePos = lanePos + transform.right * sideOffset;

        selfUI.status = "Avoiding";

        if (tableUI)
        {
            tableUI.SetCollisionMessage(
                $"{selfUI.agentName} avoided collision with {avoidedAgentName}"
            );
        }
    }

    void MoveSide()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, sidePos, sideMoveSpeed * Time.deltaTime);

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
            transform.position, lanePos, returnSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, lanePos) < 0.05f)
        {
            self.externallyControlled = false;
            self.ResumeAgent();
            state = State.Idle;

            selfUI.status = "In Progress";

            
        }
    }
    void OnDrawGizmos()
{
    if (!Application.isPlaying) return;

    Vector3 origin = transform.position + Vector3.up * 0.4f;

    Gizmos.color = Color.yellow;
    Gizmos.DrawLine(origin, origin + transform.forward * rayDistance);

    Gizmos.color = Color.red;
    Gizmos.DrawLine(origin, origin + (transform.forward + transform.right * 0.5f).normalized * rayDistance);
    Gizmos.DrawLine(origin, origin + (transform.forward - transform.right * 0.5f).normalized * rayDistance);

    Gizmos.color = Color.blue;
    Gizmos.DrawSphere(sidePos, 0.25f);

    Gizmos.color = Color.green;
    Gizmos.DrawSphere(lanePos, 0.25f);
}


}
