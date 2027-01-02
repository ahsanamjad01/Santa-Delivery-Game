using UnityEngine;
//using Bgames;

public class cameraController : MonoBehaviour
{
    [System.Serializable]
    public class CameraPoint
    {
        public Transform point;
        public float radius = 10f;
    }

    [SerializeField] private Transform Santa;
    [SerializeField] private CameraPoint[] points;
    [SerializeField] private float moveSmoothTime = 0.6f;
    [SerializeField, Range(0f, 1f)] private float playerFollowAmount = 0.2f;
    [SerializeField] private float playerFollowMaxOffset = 3f;

    private int currentIndex;
    private Vector3 moveVelocity;
    private float camZ;

    void Awake()
    {
        camZ = transform.position.z;
    }

    void Start()
    {
        if (points.Length == 0 || Santa == null) return;

        currentIndex = FindBestPoint();
        Vector3 p = points[currentIndex].point.position;
        transform.position = new Vector3(p.x, p.y, camZ);
    }

    void LateUpdate()
    {
        if (points.Length == 0 || Santa == null) return;

        if (!IsInside(currentIndex))
            currentIndex = FindBestPoint();

        Vector3 pointPos = points[currentIndex].point.position;
        Vector2 playerOffset = Santa.position + new Vector3(0, 2, 0) - pointPos;
        float offsetLimit = Mathf.Min(playerFollowMaxOffset, points[currentIndex].radius);
        playerOffset = Vector2.ClampMagnitude(playerOffset, offsetLimit) * playerFollowAmount;

        Vector3 desired = new Vector3(
            pointPos.x + playerOffset.x,
            pointPos.y + playerOffset.y,
            camZ
        );

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref moveVelocity, moveSmoothTime);
    }

    private bool IsInside(int index)
    {
        Vector2 diff = Santa.position - points[index].point.position;
        return diff.sqrMagnitude <= points[index].radius * points[index].radius;
    }

    private int FindBestPoint()
    {
        int best = -1;
        float bestDist = float.MaxValue;

        for (int i = 0; i < points.Length; i++)
        {
            if (!IsInside(i)) continue;
            float d = ((Vector2)(Santa.position - points[i].point.position)).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = i; }
        }
        if (best != -1) return best;

        float bestEdge = float.MaxValue;
        for (int i = 0; i < points.Length; i++)
        {
            float edge = Vector2.Distance(Santa.position, points[i].point.position) - points[i].radius;
            if (edge < bestEdge) { bestEdge = edge; best = i; }
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        if (points == null) return;
        Gizmos.color = Color.cyan;
        foreach (var p in points)
        {
            if (p.point == null) continue;
            Gizmos.DrawWireSphere(p.point.position, p.radius);
        }
    }
}