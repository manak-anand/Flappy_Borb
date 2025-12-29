using UnityEngine;

public class GrappleController : MonoBehaviour
{
    public float maxLength = 8f;
    public float reelSpeed = 3f;
    public LayerMask anchorMask;

    Rigidbody2D rb;
    DistanceJoint2D joint;
    LineRenderer line;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.05f;
        line.endWidth = 0.05f;
        line.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            Attach();

        if (Input.GetMouseButtonDown(1))
            Detach();

        if (joint != null)
            Reel();
    }

    void LateUpdate()
    {
        if (joint == null)
        {
            line.enabled = false;
            return;
        }

        line.enabled = true;
        line.SetPosition(0, transform.position);
        line.SetPosition(1, joint.connectedAnchor);
    }

    void Attach()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouse - transform.position);

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            dir.normalized,
            maxLength,
            anchorMask
        );

        if (!hit) return;

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = hit.point;
        joint.distance = Vector2.Distance(transform.position, hit.point);
        joint.maxDistanceOnly = false;
        joint.enableCollision = true;
    }

   void Reel()
{
    // W = reel in, S = reel out
    float input = Input.GetAxisRaw("Vertical");

    joint.distance -= input * reelSpeed * Time.deltaTime;
    joint.distance = Mathf.Clamp(joint.distance, 0.5f, maxLength);
}
    void Detach()
    {
        if (joint != null) Destroy(joint);
    }
}
