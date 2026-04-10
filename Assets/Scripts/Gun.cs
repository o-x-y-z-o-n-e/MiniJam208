using UnityEngine;

public class Gun : MonoBehaviour {
	
	[SerializeField] private float motionScale;
	[Space]
	[SerializeField] private Vector2 rotateSwayStrength;
	[SerializeField] private Vector2 rotateSwaySpeed;
	[Space]
	[SerializeField] private Vector2 moveSwayStrength;
	[SerializeField] private Vector2 moveSwaySpeed;
	[Space]
	[SerializeField] private Vector2 bobStrength;
	[Space]
	[SerializeField] private float perlinStrength;
	[SerializeField] private float perlinSpeed;
	[Space]
	[SerializeField] private float jumpDropStrength;
	[SerializeField] private float jumpDropSpeed;
	[Space]
	[SerializeField] private float landDropStrength;
	[SerializeField] private float landDropSpeed;
	[Space]
	[SerializeField] private float fireRate;
	[Space]
	[SerializeField] private float recoilStrength;
	[SerializeField] private float recoilSpeed;
	[SerializeField] private float recoilSettle;
	[Space]
	[SerializeField] private Transform projectileSpawn;
	[SerializeField] private Projectile projectilePrefab;

	private Vector3 basePosition;
	private Player player;
	private CharacterController characterController;

	private Vector2 moveSway;
	private Vector3 rotateSway;
	private Vector3 rotateSwayVelocity;
	
	private float jumpDrop;
	private float landDrop;

	private float cooldown;
	private float recoil;
	private float recoilVelocity;
	private bool recoilActive;

	private void Awake() {
		player = GetComponentInParent<Player>();
		characterController = GetComponentInParent<CharacterController>();
	}

	private void Start() {
		basePosition = transform.localPosition;
	}

	private void Update() {
		Motion();
		Firing();
	}

	private void Motion() {
		Vector3 position = basePosition;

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
		position.x += bobStrength.x * motionScale * Mathf.Sin(player.BobCounter) * bobMultiplier;
		position.y += bobStrength.y * motionScale * Mathf.Cos(player.BobCounter * 2) * bobMultiplier;
		
		float p1 = (Mathf.PerlinNoise(Time.time * 0.25F * perlinSpeed, 0) - 0.5F) * 0.05F * perlinStrength;
		float p2 = (Mathf.PerlinNoise(0, Time.time * 0.25F * perlinSpeed) - 0.5F) * 0.05F * perlinStrength;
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

		if(recoilActive) {
			recoil += Time.deltaTime * recoilVelocity;
			if(recoil >= recoilStrength) {
				recoilActive = false;
			}
		} else {
			recoil = Mathf.SmoothDamp(recoil, 0.0F, ref recoilVelocity, recoilSettle, Mathf.Infinity, Time.deltaTime);
		}
		position.z -= recoil;
		
		transform.localPosition = position;
	}

	private void Firing() {
		if(cooldown > 0.0F) {
			cooldown -= Time.deltaTime;
			return;
		}
		if(Input.GetMouseButton(0)) {
			cooldown = 1.0F / fireRate;
			Shoot();
		}
	}

	private void Shoot() {
		recoilActive = true;
		recoilVelocity = recoilSpeed;
		Instantiate(projectilePrefab, projectileSpawn.position, projectileSpawn.rotation);
	}

}
