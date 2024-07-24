using Assets.Scripts;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> trunks = new List<GameObject>();
    [SerializeField] private Transform startPos;
    [SerializeField] private Game game;

    private const float offset = 1.558f;

    private float nextPosY;
   
    private void OnDisable()
    {
        game.OnInstanceNextTrunk -= InstantiateOneTrunk;
    }
    private void Start()
    {
        SetToSpawn();
    }
    public void SetToSpawn()
    {
        nextPosY = startPos.position.y;
        InstantiateTrunks();
        game.RestartPlayer();
        game.OnInstanceNextTrunk += InstantiateOneTrunk;
    }    
    private void InstantiateTrunks()
    {
        foreach (var trunk in trunks)
        {
            var instance = Instantiate(trunk, new Vector3(0, nextPosY, 0), Quaternion.identity);
            nextPosY += offset;
            game.spawnedTrunks.Add(instance.GetComponent<TrunkBehavior>());
        }
        game.SubscribeTrunks();
        nextPosY -= offset;
    }  
    public void InstantiateOneTrunk()
    {
        var instance = Instantiate(trunks[Random.Range(0, trunks.Count)], new Vector3(0, nextPosY, 0), Quaternion.identity);
        game.spawnedTrunks.Add(instance.GetComponent<TrunkBehavior>());
        game.SubscribeTrunks();
    }
}
