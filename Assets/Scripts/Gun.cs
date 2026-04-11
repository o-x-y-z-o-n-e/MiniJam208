using System.Diagnostics;
using UnityEngine;
using UnityEngine.ProBuilder;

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
	[SerializeField] private float holsterSpeed;
	[SerializeField] private Vector3 holsterPositionOffset;
	[SerializeField] private Vector3 holsterRotationOffset;
	[Space]
	[SerializeField] private Transform projectileSpawn;
	[SerializeField] private Projectile projectileFirePrefab;
	[SerializeField] private Projectile projectileWaterPrefab;
	[SerializeField] private Projectile projectileGrassPrefab;
	[SerializeField] private Projectile projectileRockPrefab;
	[SerializeField] private Projectile projectileElectricPrefab;
	[SerializeField] private Projectile projectileMetalPrefab;
	[Space]
	[SerializeField] private ParticleSystem muzzleFireEffect;
	[SerializeField] private ParticleSystem muzzleWaterEffect;
	[SerializeField] private ParticleSystem muzzleGrassEffect;
	[SerializeField] private ParticleSystem muzzleRockEffect;
	[SerializeField] private ParticleSystem muzzleElectricEffect;
	[SerializeField] private ParticleSystem muzzleMetalEffect;

	private Vector3 basePosition;
	private Quaternion baseRotation;
	private Player player;
	private CharacterController characterController;
	private Sword sword;

	private Vector2 moveSway;
	private Vector3 rotateSway;
	private Vector3 rotateSwayVelocity;
	
	private float jumpDrop;
	private float landDrop;

	private float cooldown;
	private float recoil;
	private float recoilVelocity;
	private bool recoilActive;

	private float holsterTimer;

	private ElementType mode;

	private void Awake() {
		player = GetComponentInParent<Player>();
		characterController = GetComponentInParent<CharacterController>();
		sword = transform.parent.GetComponentInChildren<Sword>();
	}

	private void Start() {
		basePosition = transform.localPosition;
		baseRotation = transform.localRotation;
		mode = ElementType.Fire;
		player.HUD.UpdateGunMode(mode);
	}

	private void Update() {
		SelectMode();
		Firing();
		Motion();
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

		if(sword != null && sword.IsSwinging) {
			if(holsterTimer < 1.0F) {
				holsterTimer += Time.deltaTime * Mathf.Max(holsterSpeed, Mathf.Epsilon);
				if(holsterTimer >= 1.0F) {
					holsterTimer = 1.0F;
				}
			}
			float t = Mathf.SmoothStep(0.0F, 1.0F, holsterTimer);
			position += holsterPositionOffset * t;
			rotation *= Quaternion.Euler(holsterRotationOffset * t);
		} else {
			if(holsterTimer > 0.0F) {
				holsterTimer -= Time.deltaTime * Mathf.Max(holsterSpeed, Mathf.Epsilon);
				if(holsterTimer <= 0.0F) {
					holsterTimer = 0.0F;
				}
			}
			float t = Mathf.SmoothStep(0.0F, 1.0F, holsterTimer);
			position += holsterPositionOffset * t;
			rotation *= Quaternion.Euler(holsterRotationOffset * t);
		}
		
		transform.localPosition = position;
		transform.localRotation = rotation;
	}

	private void SelectMode() {
		if(Input.mouseScrollDelta.y > 0.0F) {
			int index = (int)(mode - 1);
			if(index < 0) {
				index = 5;
			}
			mode = (ElementType)index;
			player.HUD.UpdateGunMode(mode);
		} else if(Input.mouseScrollDelta.y < 0.0F) {
			int index = (int)(mode + 1);
			if(index > 5) {
				index = 0;
			}
			mode = (ElementType)index;
			player.HUD.UpdateGunMode(mode);
		}
	}

	private void Firing() {
		if(cooldown > 0.0F) {
			cooldown -= Time.deltaTime;
			return;
		}
		if(holsterTimer > 0.0F) return;
		if(Input.GetMouseButton(0)) {
			cooldown = 1.0F / fireRate;
			Shoot();
		}
	}

	private void Shoot() {
		recoilActive = true;
		recoilVelocity = recoilSpeed;
		Projectile prefab = mode switch {
			ElementType.Fire => projectileFirePrefab,
			ElementType.Water => projectileWaterPrefab,
			ElementType.Grass => projectileGrassPrefab,
			ElementType.Rock => projectileRockPrefab,
			ElementType.Electric => projectileElectricPrefab,
			ElementType.Metal => projectileMetalPrefab
		};
		var projectile = Instantiate(
			prefab,
			projectileSpawn.position,
			Quaternion.FromToRotation(Vector3.forward, (player.AimPoint - projectileSpawn.position).normalized)
		);
		projectile.name = prefab.name;
		ParticleSystem muzzleEffect = mode switch {
			ElementType.Fire => muzzleFireEffect,
			ElementType.Water => muzzleWaterEffect,
			ElementType.Grass => muzzleGrassEffect,
			ElementType.Rock => muzzleRockEffect,
			ElementType.Electric => muzzleElectricEffect,
			ElementType.Metal => muzzleMetalEffect
		};
		muzzleEffect?.Play();
	}

}