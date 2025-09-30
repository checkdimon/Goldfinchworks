
using UnityEngine;

public class CraneRemoteController : MonoBehaviour
{
    [SerializeField] private PhysicalButton upButton;
    [SerializeField] private PhysicalButton downButton;
    [SerializeField] private PhysicalButton leftButton;
    [SerializeField] private PhysicalButton rightButton;
    [SerializeField] private PhysicalButton forwardButton;
    [SerializeField] private PhysicalButton backwardButton;

    private void Start()
    {
        upButton.OnPress += OnButtonPressed;
        downButton.OnPress += OnButtonPressed;
        leftButton.OnPress += OnButtonPressed;
        rightButton.OnPress += OnButtonPressed;
        forwardButton.OnPress += OnButtonPressed;
        backwardButton.OnPress += OnButtonPressed;

        upButton.OnRelease += OnButtonReleased;
        downButton.OnRelease += OnButtonReleased;
        leftButton.OnRelease += OnButtonReleased;
        rightButton.OnRelease += OnButtonReleased;
        forwardButton.OnRelease += OnButtonReleased;
        backwardButton.OnRelease += OnButtonReleased;
    }

    private void OnDestroy()
    {
        upButton.OnPress -= OnButtonPressed;
        downButton.OnPress -= OnButtonPressed;
        leftButton.OnPress -= OnButtonPressed;
        rightButton.OnPress -= OnButtonPressed;
        forwardButton.OnPress -= OnButtonPressed;
        backwardButton.OnPress -= OnButtonPressed;

        upButton.OnRelease -= OnButtonReleased;
        downButton.OnRelease -= OnButtonReleased;
        leftButton.OnRelease -= OnButtonReleased;
        rightButton.OnRelease -= OnButtonReleased;
        forwardButton.OnRelease -= OnButtonReleased;
        backwardButton.OnRelease -= OnButtonReleased;
    }

    private void OnButtonPressed(EPhysicalButtonType buttonType)
    {
        EventBus.CranePressMove.Invoke(buttonType);
    }

    private void OnButtonReleased(EPhysicalButtonType _)
    {
        EventBus.CraneReleaseMove.Invoke();
    }
}
