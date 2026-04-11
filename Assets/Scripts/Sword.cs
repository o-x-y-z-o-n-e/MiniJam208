using UnityEngine;

public class Sword : MonoBehaviour {

	public bool IsSwinging => swingStage > 0;
	
	[SerializeField] private float motionScale;
	[Space]
	[SerializeField] private Vector2 rotateSwayStrength;
	[SerializeField] private Vector2 rotateSwaySpeed;
	[Space]
	[SerializeField] private Vector2 moveSwayStrength;
	[SerializeField] private Vector2 moveSwaySpeed;
	[Space]
	[SerializeField] private Vector2 bobStrength;
	[SerializeField] private float bobOffset;
	[Space]
	[SerializeField] private float perlinStrength;
	[SerializeField] private float perlinSpeed;
	[SerializeField] private float perlinOffset;
	[Space]
	[SerializeField] private float jumpDropStrength;
	[SerializeField] private float jumpDropSpeed;
	[Space]
	[SerializeField] private float landDropStrength;
	[SerializeField] private float landDropSpeed;
	[Space]
	[SerializeField] private Vector3 swingStartPosition;
	[SerializeField] private Vector3 swingEndPosition;
	[SerializeField] private Vector3 swingStartRotation;
	[SerializeField] private Vector3 swingEndRotation;
	[SerializeField] private float swingExtendDistance;
	
	[SerializeField] private float swingStage1Duration;
	[SerializeField] private float swingStage2Duration;
	[SerializeField] private float swingStage3Duration;
	
	private Vector3 basePosition;
	private Quaternion baseRotation;
	private Player player;
	private CharacterController characterController;

	private Vector2 moveSway;
	private Vector3 rotateSway;
	private Vector3 rotateSwayVelocity;
	
	private float jumpDrop;
	private float landDrop;

	private Vector3 swingAnchorPosition;
	private Quaternion swingAnchorRotation;
	private float swingTimer;
	private int swingStage;
	private bool queueSwing;

	private void Awake() {
		player = GetComponentInParent<Player>();
		characterController = GetComponentInParent<CharacterController>();
	}

	private void Start() {
		basePosition = transform.localPosition;
		baseRotation = transform.localRotation;
	}

	private void Update() {
		Motion();
		if(Input.GetMouseButtonDown(1) || queueSwing) {
			if(swingStage == 0) {
				swingStage = 1;
				swingAnchorPosition = transform.localPosition;
				swingAnchorRotation = transform.localRotation;
				swingTimer = 0.0F;
				queueSwing = false;
			} else if(swingStage > 1) {
				queueSwing = true;
			}
		}
	}
    
	private void Motion() {
		Vector3 position = basePosition;
		Quaternion rotation = baseRotation;

		Vector3 velocity = player.DesiredVelocity;
		Vector3 velocityScaled = velocity / player.WalkSpeed;
		Vector3 velocityScaledRealtive = player.transform.InverseTransformVector(velocityScaled);

		rotateSway.x = Mathf.SmoothDamp(
			rotateSway.x,
			-Input.GetAxis("Mouse X") * rotateSwayStrength.x,
			ref rotateSwayVelocity.x,
			1.0F / Mathf.Max(rotateSwaySpeed.x, float.Epsilon),
			Mathf.Infinity,
			Time.deltaTime
		);
		
		rotateSway.y = Mathf.SmoothDamp(
			rotateSway.y,
			-Input.GetAxis("Mouse Y") * rotateSwayStrength.y,
			ref rotateSwayVelocity.y,
			1.0F / Mathf.Max(rotateSwaySpeed.y, float.Epsilon),
			Mathf.Infinity,
			Time.deltaTime
		);
		
		position.x += rotateSway.x * motionScale;
		position.y += rotateSway.y * motionScale;

		moveSway.x = Mathf.MoveTowards(
			moveSway.x,
			-velocityScaledRealtive.x * moveSwayStrength.x,
			Time.deltaTime * moveSwaySpeed.x
		);
		moveSway.y = Mathf.MoveTowards(
			moveSway.y,
			-velocityScaledRealtive.z * moveSwayStrength.y,
			Time.deltaTime * moveSwaySpeed.y
		);
		position.z += moveSway.y * motionScale;
		position.x += moveSway.x * motionScale;

		float bobMultiplier = Mathf.Clamp01(player.BobMoveMultiplier * player.BobGroundMultiplier);
		position.x += bobStrength.x * motionScale * Mathf.Sin(player.BobCounter + bobOffset) * bobMultiplier;
		position.y += bobStrength.y * motionScale * Mathf.Cos(player.BobCounter * 2 + bobOffset) * bobMultiplier;
		
		float p1 = (Mathf.PerlinNoise(Time.time * 0.25F * perlinSpeed + perlinOffset, 0) - 0.5F) * 0.05F * perlinStrength;
		float p2 = (Mathf.PerlinNoise(0, Time.time * 0.25F * perlinSpeed + perlinOffset) - 0.5F) * 0.05F * perlinStrength;
		position.x += p1 * motionScale;
		position.y += p2 * motionScale;

		jumpDrop = Mathf.MoveTowards(
			jumpDrop,
			characterController.isGrounded ? 0.0F : player.DesiredVelocity.y,
			Time.deltaTime * jumpDropSpeed
		);
		position.y -= jumpDrop * jumpDropStrength * motionScale;
		
		landDrop = Mathf.MoveTowards(
			landDrop,
			-player.CameraHeightDrift,
			Time.deltaTime * landDropSpeed
		);
		position.y -= landDrop * landDropStrength * motionScale;

		if(swingStage == 1) {
			swingTimer += Time.deltaTime;
			float t = swingTimer / Mathf.Max(swingStage1Duration, Mathf.Epsilon);
			position = Vector3.Lerp(swingAnchorPosition, basePosition + swingStartPosition, t);
			rotation = Quaternion.Slerp(swingAnchorRotation, baseRotation * Quaternion.Euler(swingStartRotation), t);
			if(swingTimer >= swingStage1Duration) {
				swingTimer = 0.0F;
				swingAnchorPosition = position;
				swingAnchorRotation = rotation;
				swingStage = 2;
			}
		} else if(swingStage == 2) {
			swingTimer += Time.deltaTime;
			float t = swingTimer / Mathf.Max(swingStage2Duration, Mathf.Epsilon);
			float extend = Mathf.Sin(t * Mathf.PI) * swingExtendDistance;
			position = Vector3.Lerp(swingAnchorPosition, basePosition + swingEndPosition, t) + Vector3.forward * extend;
			rotation = Quaternion.Slerp(swingAnchorRotation, baseRotation * Quaternion.Euler(swingEndRotation), t);
			if(swingTimer >= swingStage2Duration) {
				swingTimer = 0.0F;
				swingAnchorPosition = position;
				swingAnchorRotation = rotation;
				swingStage = 3;
			}
		} else if(swingStage == 3) {
			swingTimer += Time.deltaTime;
			float t = swingTimer / Mathf.Max(swingStage3Duration, Mathf.Epsilon);
			position = Vector3.Lerp(swingAnchorPosition, position, t);
			rotation = Quaternion.Slerp(swingAnchorRotation, rotation, t);
			if(swingTimer >= swingStage3Duration) {
				swingTimer = 0.0F;
				swingAnchorPosition = position;
				swingAnchorRotation = rotation;
				swingStage = 0;
			}
		}
		
		transform.localPosition = position;
		transform.localRotation = rotation;
	}

}
