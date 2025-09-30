
using System.Linq;
using UnityEngine;
using TMPro;

public class GasAnalyzer : Pickable
{
    private const string DZNotFoundText = "DZ not found!";

    [Header("References")]
    [SerializeField] private PhysicalButton onOffButton;
    [SerializeField] private Renderer displayRenderer;
    [SerializeField] private TextMeshProUGUI displayText;

    [Header("Settings")]
    [SerializeField] private Color displayOffColor = Color.black;
    [SerializeField] private Color displayOnColor = Color.cyan;
    [SerializeField] private float holdTimeToToggle = 3f;

    [Header("Pickup Settings")]
    [SerializeField] private Vector3 pickupLocalPosition = Vector3.zero;
    [SerializeField] private Vector3 pickupLocalEulerAngles = Vector3.zero;

    private bool isOn;
    private float buttonHoldTimer;
    private bool isButtonHeld;

    public bool IsOn => isOn;

    private void Start()
    {
        SetStateDevice(isOn);

        onOffButton.OnPress += OnButtonPressed;
        onOffButton.OnRelease += OnButtonReleased;
    }

    private void OnDestroy()
    {
        onOffButton.OnPress -= OnButtonPressed;
        onOffButton.OnRelease -= OnButtonReleased;
    }

    private void Update()
    {
        if (isButtonHeld)
        {
            buttonHoldTimer += Time.deltaTime;
            var t = Mathf.Clamp01(buttonHoldTimer / holdTimeToToggle);
            var startColor = isOn ? displayOnColor : displayOffColor;
            var endColor = isOn ? displayOffColor : displayOnColor;
            displayRenderer.material.color = Color.Lerp(startColor, endColor, t);
            if (buttonHoldTimer >= holdTimeToToggle)
            {
                SetStateDevice(!isOn);
            }
        }
    }

    public override void PickUp(Transform parent)
    {
        base.PickUp(parent);
        transform.localPosition = pickupLocalPosition;
        transform.localRotation = Quaternion.Euler(pickupLocalEulerAngles);
        transform.localScale = Vector3.one;
    }

    public void OnOnOffButtonPress()
    {
        isButtonHeld = true;
    }

    public void OnOnOffButtonRelease()
    {
        SetStateDevice(isOn);
    }

    public void SetText(string text)
    {
        displayText.text = text;
    }

    private void OnButtonPressed(EPhysicalButtonType buttonType)
    {
        switch (buttonType)
        {
            case EPhysicalButtonType.OnOff:
                OnOnOffButtonPress();
                break;
            default:
                return;
        }
    }

    private void OnButtonReleased(EPhysicalButtonType buttonType)
    {
        switch (buttonType)
        {
            case EPhysicalButtonType.OnOff:
                OnOnOffButtonRelease();
                break;
            default:
                return;
        }
    }

    private void SetStateDevice(bool state)
    {
        isOn = state;
        isButtonHeld = false;
        buttonHoldTimer = 0f;
        if (isOn)
        {
            displayRenderer.material.color = displayOnColor;
        }
        else
        {
            displayRenderer.material.color = displayOffColor;
            displayText.text = "";
        }
    }
}
