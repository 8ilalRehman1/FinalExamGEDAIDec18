using Chapter.Singleton;
using System;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public GameObject player;
    public bool isGameOver = false;

    // Update is called once per frame
    void Update()
    {
        if(isGameOver == true)
        {
            Destroy(player);
            Debug.Log("YOU LOSE");
            Application.Quit();
        }
    }
    public void gameOver()
    {
        isGameOver = true;
    }
}
