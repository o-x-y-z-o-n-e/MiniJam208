using UnityEngine;

public class GameManager : MonoBehaviour {
    
    public bool IsPaused => isPaused;

    private MenuManager menuManager;

    [SerializeField] private MainMenu mainMenu;
    [SerializeField] private SettingsMenu settingsMenu;
    [SerializeField] private PauseMenu pauseMenu;

    private bool isPaused;
    
    private void Awake() {
        menuManager = FindObjectOfType<MenuManager>();
    }
    
    private void Start() {
        SetPaused(false);
    }
    
    private void Update() {
        if(Input.GetKeyDown(KeyCode.Escape)) {
            if(mainMenu.gameObject.activeSelf) {
                
            } else if(settingsMenu.gameObject.activeSelf) {
                settingsMenu.gameObject.SetActive(false);
            } else {
                SetPaused(!isPaused);
            }
        }
    }

    public void SetPaused(bool paused) {
        isPaused = paused;
        pauseMenu.gameObject.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }
}
