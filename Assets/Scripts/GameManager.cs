using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour {
    
    public bool IsPaused => isPaused;

    private MenuManager menuManager;

    [SerializeField] private MainMenu mainMenu;
    [SerializeField] private SettingsMenu settingsMenu;
    [SerializeField] private PauseMenu pauseMenu;

    [Space]
    [SerializeField] private List<Wave> waves;
    [SerializeField] private float minSpawnDistanceToPlayer;
    [SerializeField] private float maxSpawnDistanceFromOrigin;

    private Player player;
    
    private bool isPaused;
    private float gameTimer;
    private int nextWaveIndex;
    private bool ended;
    
    private Queue<Enemy> spawnQueue;
    private List<Vector3> spawnpointCandidates;
    
    private void Awake() {
        menuManager = FindObjectOfType<MenuManager>();
        spawnQueue = new();
        spawnpointCandidates = new();
        player = FindAnyObjectByType<Player>();
    }
    
    private void Start() {
        SetPaused(false);
        nextWaveIndex = 0;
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

        if(isPaused || ended) {
            return;
        }
        
        gameTimer += Time.deltaTime;
        
        while(spawnQueue.Count > 0) {
            Vector3? spawnpoint = GetAvailableSpawnpoint();
            if(spawnpoint != null) {
                Enemy prefab = spawnQueue.Dequeue();
                Enemy instance = Instantiate(
                    prefab,
                    spawnpoint.Value,
                    Quaternion.FromToRotation(
                        Vector3.forward,
                        Vector3.ProjectOnPlane(-spawnpoint.Value, Vector3.up).normalized
                    )
                );
                instance.name = prefab.name;
            } else {
                break;
            }
        }

        if(nextWaveIndex < waves.Count) {
            if(gameTimer <= waves[nextWaveIndex].SpawnTime) {
                foreach(var prefab in waves[nextWaveIndex].EnemyPrefabs) {
                    spawnQueue.Enqueue(prefab);
                }
                nextWaveIndex++;
                if(nextWaveIndex >= waves.Count) {
                    End();
                }
            }
        }
    }

    private Vector3? GetAvailableSpawnpoint() {
        spawnpointCandidates.Clear();
        
        // TODO
        // Random.insideUnitCircle
        
        // foreach(var spawnpoint in spawnpoints) {
        //     // TODO: check if spot is free
        //     Vector3 delta = Vector3.ProjectOnPlane(player.transform.position - spawnpoint.position, Vector3.up);
        //     if(delta.magnitude > minSpawnDistanceToPlayer) {
        //         spawnpointCandidates.Add(spawnpoint);
        //     }
        // }
        if(spawnpointCandidates.Count == 0) return null;
        return spawnpointCandidates[Random.Range(0, spawnpointCandidates.Count)];
    }

    public void SetPaused(bool paused) {
        isPaused = paused;
        pauseMenu.gameObject.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    private void End() {
        ended = true;
        // TODO
    }
}

public enum ElementType {
    Fire,
    Water,
    Grass,
    Rock,
    Electric,
    Metal
}

[Serializable]
public class Wave {

    public string DisplayName;
    public float SpawnTime;
    public List<Enemy> EnemyPrefabs;

}