using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Scene Transition script handles scene changes based on the current scene
/// <summary>
public class SceneTransition : MonoBehaviour
{
    [Header("Ensure these two fields are assigned in the inspector")]
    public RoomManager roomMngr;
    public MonsterManager monsterMngr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isLevelCleared()) {
            SceneManager.LoadScene("WinScreen");
        }
    }

    private bool isLevelCleared() {
        return ((roomMngr.GetTotalFire() == 0) && (monsterMngr.GetTotalMonsters() == 0));
    }
}
