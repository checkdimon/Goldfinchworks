
using UnityEngine.Events;

public static class EventBus
{
    public static UnityEvent<EPhysicalButtonType> CranePressMove = new UnityEvent<EPhysicalButtonType>();

    public static UnityEvent CraneReleaseMove = new UnityEvent();
}
