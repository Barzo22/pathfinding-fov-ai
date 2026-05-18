using UnityEngine;
public class CharacterFOV : MonoBehaviour
{
    public Transform target;
    public float viewRadius = 8f;
    public float viewAngle = 90f;
    public NPC ownerNPC;

    public bool InFOV(Transform obj)
    {
        Vector3 dir = obj.position - transform.position;

        if (dir.magnitude <= viewRadius)
        {
            if (Vector3.Angle(transform.forward, dir) <= viewAngle * 0.5f)
                return GameManager.Instance.LineOfSight(transform.position, obj.position);
        }

        return false;
    }

    public bool CanSeeTarget()
    {
        return target != null && InFOV(target);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;

        Gizmos.DrawLine(transform.position, transform.position + left * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
    }
    private Vector3 DirFromAngle(float angleDegrees)
    {
        float radians = (angleDegrees + transform.eulerAngles.y) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(radians), 0, Mathf.Cos(radians));
    }
}
