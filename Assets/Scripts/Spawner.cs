using Assets.Scripts;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> trunks = new List<GameObject>();
    [SerializeField] private Transform startPos;
    [SerializeField] private Game game;

    private const float offset = 1.558f;

    private Transform nextPos;
    private void Start()
    {
        nextPos = startPos;

        InstantiateTrunks();
    }
    private void InstantiateTrunks()
    {
        foreach (var trunk in trunks)
        {
            var instance = Instantiate(trunk, nextPos.position, Quaternion.identity);
            nextPos.position += new Vector3(0, offset, 0);
            game.spawnedTrunks.Add(instance.GetComponent<TrunkBehavior>());
        }
        game.SubscribeTrunks();
    }    
}
