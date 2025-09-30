using UnityEngine;

public class Wire : MonoBehaviour
{
    [SerializeField] private Transform[] cableBones;

    private Transform startPoint;
    private Transform endPoint;

    public void SetPoints(Transform start, Transform end)
    {
        startPoint = start;
        endPoint = end;
    }

    private void LateUpdate()
    {
        if (startPoint == null || endPoint == null)
            return;

        Vector3 startPos = startPoint.position;
        Vector3 endPos = endPoint.position;
        Quaternion startRot = startPoint.rotation;
        Quaternion endRot = endPoint.rotation;

        for (int i = 0; i < cableBones.Length; i++)
        {
            float t = (float)i / (cableBones.Length - 1);
            cableBones[i].position = Vector3.Lerp(startPos, endPos, t);
            cableBones[i].rotation = Quaternion.Slerp(startRot, endRot, t);
        }
    }
}