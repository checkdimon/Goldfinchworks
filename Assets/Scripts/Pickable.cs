
using UnityEngine;

public abstract class Pickable : MonoBehaviour
{
    protected bool isPickedUp;
    protected Transform pickParent;
    private Vector3 originalScale;

    public bool IsPickedUp => isPickedUp;

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
    }

    public virtual void PickUp(Transform parent)
    {
        isPickedUp = true;
        pickParent = parent;
        Vector3 worldScale = transform.lossyScale;
        transform.SetParent(parent);
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
        transform.localScale = new Vector3(
            worldScale.x / parent.lossyScale.x,
            worldScale.y / parent.lossyScale.y,
            worldScale.z / parent.lossyScale.z
        );
    }

    public virtual void Drop()
    {
        isPickedUp = false;
        pickParent = null;
        transform.SetParent(null);
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false;
        transform.localScale = originalScale;
    }
}