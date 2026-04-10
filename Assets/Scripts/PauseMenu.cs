using UnityEngine;

public class PauseMenu : MonoBehaviour {
    
	private GameManager gameManager;

	private void Awake() {
		gameManager = FindObjectOfType<GameManager>();
	}

	public void OnResumeClicked() {
		gameManager.SetPaused(false);
	}
	
	public void OnSettingsClicked() {
		
	}
	
	public void OnQuitClicked() {
		
	}
	
}
