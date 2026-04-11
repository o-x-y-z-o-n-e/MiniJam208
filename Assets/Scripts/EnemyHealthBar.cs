using UnityEngine;

public class EnemyHealthBar : MonoBehaviour {
	
	[SerializeField] private RectTransform fill;
    
	private Camera mainCamera;

	private void Start() {
		mainCamera = Camera.main;
	}

	private void Update() {
		Vector3 dir = Vector3.ProjectOnPlane(mainCamera.transform.position - transform.position, Vector3.up).normalized;
		transform.rotation = Quaternion.FromToRotation(Vector3.forward, -dir);
	}
	
	public void UpdateHealth(float health, float maxHealth) {
		float percent = Mathf.Clamp01(health / maxHealth);
		fill.anchorMax = new(percent, 1);
	}
	
}
