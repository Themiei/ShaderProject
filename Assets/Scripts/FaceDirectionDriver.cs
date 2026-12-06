using UnityEngine;

[ExecuteAlways]
public class FaceDirectionDriver : MonoBehaviour
{
    public enum Axis 
    { 
        PosX, 
        NegX, 
        PosY, 
        NegY, 
        PosZ, 
        NegZ 
    }

    [SerializeField] private Transform head;
    [SerializeField] private Axis forwardAxis = Axis.PosZ;
    [SerializeField] private Axis rightAxis = Axis.PosX;

    private static readonly int HeadForwardID = Shader.PropertyToID("_headForward");
    private static readonly int HeadRightID = Shader.PropertyToID("_headRight");

    void OnEnable() => Publish();
    void LateUpdate() => Publish();

    void Publish()
    {
        Transform t = head != null ? head : transform;
        Shader.SetGlobalVector(HeadForwardID, GetAxis(t, forwardAxis));
        Shader.SetGlobalVector(HeadRightID, GetAxis(t, rightAxis));
    }

    static Vector3 GetAxis(Transform t, Axis axis)
    {
        switch (axis)
        {
            case Axis.PosX:
                return t.right;

            case Axis.NegX: 
                return -t.right;

            case Axis.PosY: 
                return t.up;

            case Axis.NegY: 
                return -t.up;

            case Axis.PosZ: 
                return t.forward;

            default: 
                return -t.forward;

        }
    }

    void OnDrawGizmosSelected()
    {
        Transform t = head != null ? head : transform;
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(t.position, GetAxis(t, forwardAxis) * 0.3f);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(t.position, GetAxis(t, rightAxis) * 0.3f);
    }
}
