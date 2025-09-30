using UnityEngine;

public class CraneController : MonoBehaviour
{
    private const float ReelRotationSpeed = 360f;

    [Header("Crane Parts")]
    [SerializeField] private Transform craneBeamTransform;
    [SerializeField] private Transform craneHookBaseTransform;
    [SerializeField] private Transform craneHookTransform;

    [Header("Movement Speeds")]
    [SerializeField] private float backwardSpeed = 2f;
    [SerializeField] private float forwardSpeed = 2f;
    [SerializeField] private float leftSpeed = 2f;
    [SerializeField] private float rightSpeed = 2f;
    [SerializeField] private float upSpeed = 2f;
    [SerializeField] private float downSpeed = 2f;

    [Header("Hook Reel Animation & Sound")]
    [SerializeField] private Transform hookReelTransform;
    [SerializeField] private AudioSource reelAudioSource;

    private EPhysicalButtonType currentButtonType = EPhysicalButtonType.Up;
    private bool isMoving = false;
    private bool isReelMoving = false;

    private void Start()
    {
        EventBus.CranePressMove.AddListener(OnCranePressMove);
        EventBus.CraneReleaseMove.AddListener(OnCraneReleaseMove);
    }

    private void OnDestroy()
    {
        EventBus.CranePressMove.RemoveListener(OnCranePressMove);
        EventBus.CraneReleaseMove.RemoveListener(OnCraneReleaseMove);
    }

    private void Update()
    {
        if (isMoving)
        {
            switch (currentButtonType)
            {
                case EPhysicalButtonType.Backward:
                    MoveBackward();
                    break;
                case EPhysicalButtonType.Forward:
                    MoveForward();
                    break;
                case EPhysicalButtonType.Left:
                    MoveLeft();
                    break;
                case EPhysicalButtonType.Right:
                    MoveRight();
                    break;
                case EPhysicalButtonType.Up:
                    MoveUp();
                    break;
                case EPhysicalButtonType.Down:
                    MoveDown();
                    break;
            }

            if (isReelMoving && hookReelTransform != null)
            {
                hookReelTransform.Rotate(Vector3.right, ReelRotationSpeed * Time.deltaTime, Space.Self);
            }
        }
    }

    private void OnCranePressMove(EPhysicalButtonType buttonType)
    {
        currentButtonType = buttonType;
        isMoving = true;
    }

    private void OnCraneReleaseMove()
    {
        isMoving = false;
        if (currentButtonType == EPhysicalButtonType.Up || currentButtonType == EPhysicalButtonType.Down)
        {
            StopReel();
        }
    }

    private void MoveBackward()
    {
        craneBeamTransform.Translate(Vector3.back * backwardSpeed * Time.deltaTime);
    }

    private void MoveForward()
    {
        craneBeamTransform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);
    }

    private void MoveLeft()
    {
        craneHookBaseTransform.Translate(Vector3.left * leftSpeed * Time.deltaTime);
    }

    private void MoveRight()
    {
        craneHookBaseTransform.Translate(Vector3.right * rightSpeed * Time.deltaTime);
    }

    private void MoveUp()
    {
        craneHookTransform.Translate(Vector3.up * upSpeed * Time.deltaTime);
        StartReel();
    }

    private void MoveDown()
    {
        craneHookTransform.Translate(Vector3.down * downSpeed * Time.deltaTime);
        StartReel();
    }

    private void StartReel()
    {
        if (!isReelMoving)
        {
            isReelMoving = true;
            if (reelAudioSource != null && !reelAudioSource.isPlaying)
                reelAudioSource.Play();
        }
    }

    private void StopReel()
    {
        if (isReelMoving)
        {
            isReelMoving = false;
            if (reelAudioSource != null && reelAudioSource.isPlaying)
                reelAudioSource.Stop();
        }
    }
}
