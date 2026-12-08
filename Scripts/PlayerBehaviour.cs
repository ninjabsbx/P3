
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Collider playerCollider;

    [Header("Character")]
    public Character character;

    [Header("Movement")]

    private int Speed => character != null ? character.speed : 5;


    [Header("Camera")]
    [SerializeField] private float cameraSensitivity = 200f;

    private Vector2 input;
    private Vector2 lookInput;

    private void Awake()
    {
        if (playerRb == null)
            playerRb = GetComponent<Rigidbody>();

        if (playerCollider == null)
            playerCollider = GetComponent<Collider>();

        if (playerRb != null)
        {
            playerRb.constraints |= RigidbodyConstraints.FreezeRotationX |
                                    RigidbodyConstraints.FreezeRotationZ;
        }
    }

    private void Start()
    {
        character = GameManager.Singleton.selectedCharacter;

        if (character == null)
        {
            Debug.LogError("No Character selected in GameManager!");
            return;
        }


        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null && character.characterSkin != null)
        {
            meshRenderer.material = character.characterSkin;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        input = ctx.ReadValue<Vector2>();
        input = Vector2.ClampMagnitude(input, 1f);
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }



    private void HandleMovement()
    {
        if (playerRb == null)
            return;

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            forward * input.y +
            right * input.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        playerRb.linearVelocity = new Vector3(
            moveDirection.x * Speed,
            playerRb.linearVelocity.y,
            moveDirection.z * Speed
        );
    }

    private void HandleLook()
    {
        float mouseX =
            lookInput.x *
            cameraSensitivity *
            Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);
    }

}
