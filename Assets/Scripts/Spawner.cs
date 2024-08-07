using Assets.Scripts;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> trunks = new List<GameObject>();
    [SerializeField] private Transform startPos;
    public Game Game {  get; private set; }

    private const float offset = 1.558f;

    private float nextPosY;
   
    public void SetGame(Game game)
    {
        Game = game;
    }
    private void OnDisable()
    {
        Game.OnInstanceNextTrunk -= InstantiateOneTrunk;
    }
    private void Start()
    {
        SetToSpawn();
    }
    public void SetToSpawn()
    {
        nextPosY = startPos.position.y;
        InstantiateTrunks();
        Game.RestartPlayer();
        Game.OnInstanceNextTrunk += InstantiateOneTrunk;
    }    
    private void InstantiateTrunks()
    {
        foreach (var trunk in trunks)
        {
            var instance = Instantiate(trunk, new Vector3(0, nextPosY, 0), Quaternion.identity);
            nextPosY += offset;
            Game.spawnedTrunks.Add(instance.GetComponent<TrunkBehavior>());
        }
        Game.SubscribeTrunks();
        nextPosY -= offset;
    }  
    public void InstantiateOneTrunk()
    {
        var instance = Instantiate(trunks[Random.Range(0, trunks.Count)], new Vector3(0, nextPosY, 0), Quaternion.identity);
        Game.spawnedTrunks.Add(instance.GetComponent<TrunkBehavior>());
        Game.SubscribeTrunks();
    }
}
