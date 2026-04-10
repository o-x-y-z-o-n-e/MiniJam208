using UnityEngine;

public class Projectile : MonoBehaviour {

	[SerializeField] private float force;
	[SerializeField] private float timeout;

	private float timer;
	
	private void Start() {
		GetComponent<Rigidbody>().AddRelativeForce(Vector3.forward * force);
	}

	private void Update() {
		timer += Time.deltaTime;
		if(timer > timeout) {
			Destroy(gameObject);
		}
	}
	
}
