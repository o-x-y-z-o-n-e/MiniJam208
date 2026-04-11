using UnityEngine;

public class Enemy : MonoBehaviour {
    
	[SerializeField] private float maxHealth;

	private float health;
	private EnemyHealthBar healthBar;

	private void Awake() {
		healthBar = GetComponentInChildren<EnemyHealthBar>();
	}

	private void Start() {
		health = maxHealth;
	}

	public void TakeDamage(float damage) {
		if(health <= 0.0F) return;
		health -= damage;
		if(health <= 0.0F) {
			health = 0.0F;
			healthBar.gameObject.SetActive(false);
			// TODO: destroy animation
		} else {
			healthBar.UpdateHealth(health, maxHealth);
		}
	}

}
