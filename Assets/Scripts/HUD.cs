using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour {

	[SerializeField] private RectTransform healthBarView;
	[SerializeField] private RectTransform healthBarFill;

	public void UpdateHealth(float health, float maxHealth) {
		float percent = Mathf.Clamp01(health / maxHealth);
		healthBarFill.anchorMax = new(percent, 1);
		// healthBarFill.sizeDelta = new Vector2(
		// 	healthBarView.sizeDelta.x * percent,
		// 	healthBarView.sizeDelta.y
		// );
	}

}
