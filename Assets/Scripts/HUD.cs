using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour {

	[SerializeField] private RectTransform healthBarFill;
	[Space]
	[SerializeField] private TMP_Text gunModeLabel;

	public void UpdateHealth(float health, float maxHealth) {
		float percent = Mathf.Clamp01(health / maxHealth);
		healthBarFill.anchorMax = new(percent, 1);
	}

	public void UpdateGunMode(ElementType mode) {
		gunModeLabel.text = mode.ToString();
	}

}
