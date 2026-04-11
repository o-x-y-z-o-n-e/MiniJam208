using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    
    public HUD HUD => hud;

    public float WalkSpeed => walkSpeed;
    public Vector3 DesiredVelocity => desiredVelocity;
    public float BobCounter => bobCounter;
    public float BobMoveMultiplier => bobMoveMultiplier;
    public float BobGroundMultiplier => bobGroundMultiplier;
    public float CameraHeightDrift => cameraHeightDrift;
    
    public Vector3 AimPoint => aimPoint;

    [SerializeField] private float rotateSpeed;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float walkAcceleration;
    [SerializeField] private float runSpeed;
    [SerializeField] private float runAcceleration;
    [SerializeField] private float turnAroundMultiplier;
    [SerializeField] private float groundFriction;
    [SerializeField] private float airFriction;
    [SerializeField] private float airControl;
    [SerializeField] private float gravityAcceleration;
    [SerializeField] private float stepDownForce;
    [SerializeField] private float jumpUpSpeed;
    [SerializeField] private float jumpThrustSpeed;
    [Space]
    [SerializeField] private float cameraHeightDriftMax = -0.2F;
    [SerializeField] private float cameraHeightDropScale = 0.4F;
    [SerializeField] private float cameraHeightReturn = 8.0F;
    [SerializeField] private float cameraBaseFOV;
    [SerializeField] private float cameraRunFOV;
    [SerializeField] private float cameraStrafeTilt;
    [Space]
    [SerializeField] private float bobSpeed = 6.0F;
    [SerializeField] private float bobAcceleration = 4.0F;
    [SerializeField] private float bobAmplitude = 0.15F;
    [Space]
    [SerializeField] private float maxHealth = 100;

    private GameManager gameManager;
    private HUD hud;
    private CharacterController characterController;
    private Camera camera;
    private Transform cameraPivot;
    private Vector3 desiredVelocity;
    private float cameraFOV;
    private float cameraHeight;
    private float cameraHeightLevel;
    private float cameraHeightDrift;
    private float cameraHeightDriftSpeed;
    private float cameraPitch;
    private float cameraRoll;
    private float bodyAngle;
    private bool wasGrounded;
    private float bobCounter;
    private float bobMoveMultiplier;
    private float bobGroundMultiplier;
    private float health;

    private Vector3 aimPoint;
    
    private void Awake() {
        gameManager = FindObjectOfType<GameManager>();
        camera = GetComponentInChildren<Camera>();
        cameraPivot = camera.transform.parent;
        characterController = GetComponent<CharacterController>();
        hud = FindObjectOfType<HUD>();
    }
    
    private void Start() {
        bodyAngle = transform.localEulerAngles.y;
        cameraHeightLevel = cameraPivot.localPosition.y;
        health = maxHealth;
    }

    private void Update() {
        if(gameManager.IsPaused) return;

        if(Physics.Raycast(
            camera.transform.position,
            camera.transform.forward,
            out var hit,
            1000.0F,
            LayerMask.GetMask("Default", "Enemy"))
        ) {
            aimPoint = hit.point;
        } else {
            aimPoint = camera.transform.position + camera.transform.forward * 1000.0F;
        }
        
        MoveBody();
        RotateBody();
        UpdateCameraTransform();
        
        hud.UpdateHealth(health, maxHealth);
    }

    private void FixedUpdate() {
        if(gameManager.IsPaused) return;
        CalculateDesiredVelocity();
    }

    private void CalculateDesiredVelocity() {
        Vector2 moveInput = Vector2.zero;
        if(Input.GetKey(KeyCode.W)) moveInput.y += 1;
        if(Input.GetKey(KeyCode.S)) moveInput.y -= 1;
        if(Input.GetKey(KeyCode.D)) moveInput.x += 1;
        if(Input.GetKey(KeyCode.A)) moveInput.x -= 1;

        Vector3 moveDirection = Vector3.ClampMagnitude(
            transform.right * moveInput.x + transform.forward * moveInput.y,
            1.0F
        );
        
        Vector3 actualVelocity = characterController.velocity;
        Vector3 targetVelocity = actualVelocity.sqrMagnitude > 0.001F
            ? actualVelocity
            : desiredVelocity;
        
        targetVelocity.y = 0.0F;
        bool run = Input.GetKey(KeyCode.LeftShift);
        bool stop = moveDirection.sqrMagnitude < 0.001F;
        float turnAround = Mathf.Clamp01(Vector3.Dot(
            targetVelocity.magnitude < 0.05F ? Vector3.zero : targetVelocity.normalized,
            -moveDirection
        ));
        
        float speed;
        float acceleration;
        if(stop) {
            speed = 0.0F;
            acceleration = groundFriction;
        } else if(run) {
            speed = runSpeed;
            acceleration = runAcceleration;
        } else {
            speed = walkSpeed;
            acceleration = walkAcceleration;
        }

        if(speed <= targetVelocity.magnitude && turnAround < 0.5F) {
            acceleration = characterController.isGrounded ? groundFriction : airFriction;
        } else if(characterController.isGrounded) {
            acceleration *= Mathf.Lerp(
                1.0F,
                turnAroundMultiplier,
                turnAround
            );
        } else {
            acceleration *= airControl;
        }

        bool jump = Input.GetKey(KeyCode.Space);
        
        targetVelocity = Vector3.MoveTowards(targetVelocity, moveDirection * speed, acceleration * Time.fixedDeltaTime);
        targetVelocity.y = desiredVelocity.y;
        if(characterController.isGrounded) {
            if(targetVelocity.y <= 0.0F) {
                if(!wasGrounded) {
                    cameraHeightDriftSpeed = targetVelocity.y * cameraHeightDropScale;
                    if(Physics.Raycast(transform.position + Vector3.up * 0.1F, Vector3.down, out var hit, 1.0F, LayerMask.GetMask("Default"))) {
                        transform.position = hit.point + Vector3.up * characterController.skinWidth;
                    }
                    targetVelocity.y = -stepDownForce;
                } else if(jump) {
                    targetVelocity.y += jumpUpSpeed;
                    targetVelocity += moveDirection * jumpThrustSpeed;
                }
            }
        } else {
            if(wasGrounded && targetVelocity.y <= 0.0F) {
                targetVelocity.y = -stepDownForce;
            } else {
                targetVelocity.y -= gravityAcceleration * Time.fixedDeltaTime;
            }
        }
        
        desiredVelocity = targetVelocity;
        wasGrounded = characterController.isGrounded;
    }

    private void MoveBody() {
        characterController.Move(desiredVelocity * Time.deltaTime);
    }

    private void RotateBody() {
        Vector2 rotateInput = new Vector2(Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y"));
        bodyAngle += rotateInput.x * rotateSpeed;
        cameraPitch += rotateInput.y * rotateSpeed;
        cameraPitch = Mathf.Clamp(cameraPitch, -85.0F, 85.0F);
        transform.localEulerAngles = new Vector3(0, bodyAngle, 0);
    }

    private void UpdateCameraTransform() {
        float moveSpeed = Vector3.ProjectOnPlane(characterController.velocity, Vector3.up).magnitude;
        float movePercent = Mathf.Clamp(moveSpeed, 0.0F, walkSpeed + (runSpeed - walkSpeed) / 2.0F) / Mathf.Max(walkSpeed, float.Epsilon);
        float runPercent = Mathf.Clamp(moveSpeed - walkSpeed, 0.0F, runSpeed) / Mathf.Max(runSpeed - walkSpeed, float.Epsilon);
        float strafeSpeed = Vector3.Dot(transform.right, characterController.velocity);
        float strafePercent = strafeSpeed / Mathf.Max(walkSpeed, float.Epsilon);
        
        bobMoveMultiplier = Mathf.MoveTowards(
            bobMoveMultiplier,
            movePercent,
            bobAcceleration * Time.deltaTime
        );

        bobGroundMultiplier = Mathf.MoveTowards(
            bobGroundMultiplier,
            characterController.isGrounded ? 1.0F : 0.0F,
            bobAcceleration * Time.deltaTime
        );

        bobCounter += bobSpeed * bobGroundMultiplier * bobMoveMultiplier * Time.deltaTime;
        
        float cameraBobOffset = bobAmplitude * Mathf.Sin(bobCounter) * Mathf.Clamp01(bobMoveMultiplier * bobGroundMultiplier);

        if(cameraHeightDrift < 0.0F) {
            cameraHeightDriftSpeed += cameraHeightReturn * Time.deltaTime;
        }
        cameraHeightDrift += cameraHeightDriftSpeed * Time.deltaTime;
        if(cameraHeightDrift < cameraHeightDriftMax) {
            cameraHeightDriftSpeed = 0.0F;
            cameraHeightDrift = cameraHeightDriftMax;
        } else if(cameraHeightDrift > 0.0F) {
            cameraHeightDriftSpeed = 0.0F;
            cameraHeightDrift = 0.0F;
        }
        
        cameraHeight = cameraHeightLevel + cameraHeightDrift + cameraBobOffset;
        cameraRoll = strafePercent * -cameraStrafeTilt;
        cameraFOV = cameraBaseFOV + cameraRunFOV * runPercent;
        
        cameraPivot.position = transform.position + Vector3.up * cameraHeight;
        cameraPivot.eulerAngles = new Vector3(cameraPitch, bodyAngle, cameraRoll);
        camera.transform.localEulerAngles = new Vector3(0, 0, cameraRoll);
        camera.fieldOfView = cameraFOV;
    }
    
}
