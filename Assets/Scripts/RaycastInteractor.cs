using UnityEngine;
using HTC.UnityPlugin.Vive;
using TMPro;

public class RaycastInteractor : MonoBehaviour
{
    private const string HintPickObject = "Чтобы взять предмет - нажмите на триггер (или ЛКМ)";
    private const string HintUseRemote = "Чтобы использовать предмет - нажмите на триггер (или ЛКМ)";
    private const string HintNone = "";

    [SerializeField] private Transform rayOrigin;
    [SerializeField] private Transform handTransform;
    [SerializeField] private TextMeshProUGUI hintText;

    private PhysicalButton lastButton;
    private Pickable lastPickable;

    private void Update()
    {
        Ray pointerRay;
#if UNITY_EDITOR
        pointerRay = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
#else
        pointerRay = new Ray(rayOrigin.position, rayOrigin.forward);
#endif

        if (Physics.Raycast(pointerRay, out RaycastHit pointerHit, 10f))
        {
            var hintProvider = pointerHit.collider.GetComponent<HintProvider>();
            if (hintProvider != null && !string.IsNullOrEmpty(hintProvider.HintText))
            {
                ShowHint(hintProvider.HintText);
            }
            else
            {
                var button = pointerHit.collider.GetComponent<PhysicalButton>();
                var pickable = pointerHit.collider.GetComponent<Pickable>();

                if (button != null)
                {
                    ShowHint(HintUseRemote);
                }
                else if (pickable != null && !pickable.IsPickedUp)
                {
                    ShowHint(HintPickObject);
                }
                else
                {
                    HideHint();
                }
            }
        }
        else
        {
            HideHint();
        }

        // VR
        if (ViveInput.GetPressDown(HandRole.RightHand, ControllerButton.Trigger))
        {
            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                var button = hit.collider.GetComponent<PhysicalButton>();
                if (button != null)
                {
                    button.Press();
                    lastButton = button;
                }

                var pickable = hit.collider.GetComponent<Pickable>();
                if (pickable != null && !pickable.IsPickedUp)
                {
                    pickable.PickUp(handTransform);
                    lastPickable = pickable;
                }
            }
        }
        if (ViveInput.GetPressUp(HandRole.RightHand, ControllerButton.Trigger))
        {
            if (lastButton != null)
            {
                lastButton.Release();
                lastButton = null;
            }
        }
        if (ViveInput.GetPressDown(HandRole.RightHand, ControllerButton.Grip))
        {
            if (lastPickable != null && lastPickable.IsPickedUp)
            {
                lastPickable.Drop();
                lastPickable = null;
            }
        }

        // Mouse
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            Ray ray = Camera.main.ScreenPointToRay(screenCenter);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                var button = hit.collider.GetComponent<PhysicalButton>();
                if (button != null)
                {
                    button.Press();
                    lastButton = button;
                }

                var pickable = hit.collider.GetComponent<Pickable>();
                if (pickable != null && !pickable.IsPickedUp)
                {
                    pickable.PickUp(handTransform);
                    lastPickable = pickable;
                }
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (lastButton != null)
            {
                lastButton.Release();
                lastButton = null;
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (lastPickable != null && lastPickable.IsPickedUp)
            {
                lastPickable.Drop();
                lastPickable = null;
            }
        }
    }

    private void ShowHint(string text)
    {
        hintText.text = text;
    }

    private void HideHint()
    {
        hintText.text = HintNone;
    }
}
