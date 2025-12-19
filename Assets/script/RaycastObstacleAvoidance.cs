using UnityEngine;

public class RaycastObstacleAvoidance : MonoBehaviour
{
    private PathfindingTester agent;
    private AgentUIData uiData;

    [SerializeField] float rayDistance = 6f;
    [SerializeField] float rayHeight = 0.4f;
    [SerializeField] float sideOffset = 1f;
    [SerializeField] float sideSpeed = 4f;

    private float currentSideOffset = 0f;
    private int sideDir = 0;

    void Start()
    {
        agent = GetComponent<PathfindingTester>();
        uiData = GetComponent<AgentUIData>();
    }

    void Update()
    {
        Vector3 o = transform.position + Vector3.up * rayHeight;
        bool front = Physics.Raycast(o, transform.forward, rayDistance);
        bool left = Physics.Raycast(o, -transform.right, sideOffset);
        bool right = Physics.Raycast(o, transform.right, sideOffset);

        if (!front)
        {
            currentSideOffset = Mathf.MoveTowards(currentSideOffset, 0f, sideSpeed * Time.deltaTime);
            sideDir = 0;
        }
        else
        {
            sideDir = !left ? -1 : !right ? 1 : 0;
            currentSideOffset = Mathf.MoveTowards(currentSideOffset, sideOffset * sideDir, sideSpeed * Time.deltaTime);
        }

        Vector3 lateral = transform.right * currentSideOffset;
        agent.transform.position = new Vector3(agent.transform.position.x, agent.transform.position.y, agent.transform.position.z) + lateral;

        if (uiData)
            uiData.status = currentSideOffset != 0f ? "Avoiding" : "In Progress";
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        Vector3 o = transform.position + Vector3.up * rayHeight;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(o, o + transform.forward * rayDistance);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(o, o - transform.right * sideOffset);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(o, o + transform.right * sideOffset);
    }
}
