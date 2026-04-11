using UnityEngine;

public class Projectile : MonoBehaviour {

	[SerializeField] private float speed;
	[SerializeField] private float timeout;
	[SerializeField] private float gravity;
	[Space]
	[SerializeField] private LayerMask layerMask;
	[Space]
	[SerializeField] private GameObject impactEffectPrefab;
	[SerializeField] private Vector3 impactEffectOrientation;

	private float timer;
	private Vector3 velocity;
	
	private void Start() {
		// GetComponent<Rigidbody>().AddRelativeForce(Vector3.forward * force);
		velocity = transform.forward * speed;
	}

	private void Update() {
		Vector3 anchor = transform.position;
		transform.position += velocity * Time.deltaTime;
		velocity.y -= gravity * Time.deltaTime;
		
		Vector3 delta = transform.position - anchor;
		if(Physics.Linecast(anchor, transform.position, out RaycastHit hit, layerMask)) {
			if(impactEffectPrefab != null) {
				var effect = Instantiate(
					impactEffectPrefab,
					hit.point + hit.normal * 0.01F,
					Quaternion.FromToRotation(impactEffectOrientation, hit.normal)
				);
				effect.name = impactEffectPrefab.name;
			}
			Destroy(gameObject);
		}
		
		timer += Time.deltaTime;
		if(timer > timeout) {
			Destroy(gameObject);
		}
	}
	
}
