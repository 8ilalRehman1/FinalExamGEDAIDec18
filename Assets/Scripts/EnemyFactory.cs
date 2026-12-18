using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : Factory
{
    public GameObject enemyPrefab;
    public GameObject spawnLocation;
    public List<GameObject> EnemySpawnerPrefab;
    public int poolSize = 5; //object pooling
    public float timer = 5f;
    private Queue<GameObject> pool = new Queue<GameObject>();
    float spawnTimer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < poolSize; i++) 
        { 
            CreateEnemy(); 
        }
    }
    public override Enemy CreateEnemy()
    {
        Debug.Log("New enemy coming in ");
        GameObject obj = Instantiate(enemyPrefab, spawnLocation.transform);
        return obj.GetComponent<Enemy>();
    }
}
