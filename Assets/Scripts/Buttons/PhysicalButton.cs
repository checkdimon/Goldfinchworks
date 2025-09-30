
using System;
using UnityEngine;

public class PhysicalButton : MonoBehaviour
{
    public Action<EPhysicalButtonType> OnPress;
    public Action<EPhysicalButtonType> OnRelease;

    [SerializeField] private EPhysicalButtonType buttonType;

    public void Press()
    {
        OnPress?.Invoke(buttonType);
    }

    public void Release()
    {
        OnRelease?.Invoke(buttonType);
    }
}