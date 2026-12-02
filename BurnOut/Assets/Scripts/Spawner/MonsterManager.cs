using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Monster Manager holds information needed for each individual monster.
/// For each monster type, total monster count might have to differ depending on win condition.
/// </summary>
public class MonsterManager : MonoBehaviour
{
    [Header("Ensure this is assigned in inspector")]
    public Transform playerTransform;

    [Header("Placeholder as we might need monster manager to hold spawners in the future")]
    public List<Spawner> spawners;

    private int totalMonsters;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalMonsters = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMonster() {
        totalMonsters++;
    }

    public void RemoveMonster() {
        if(totalMonsters > 0) 
            totalMonsters--;
    }

    public int GetTotalMonsters() {
        return totalMonsters;
    }

    public Transform GetPlayerTransform() {
        return playerTransform;
    }
}
