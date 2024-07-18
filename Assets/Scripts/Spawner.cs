using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> trunks = new List<GameObject>();
    [SerializeField] private Transform startPos;
    [SerializeField] private Transform leftBranch;
    [SerializeField] private Transform rightBranch;

    private const float offset = 1.558f;
    private const float leftBranchPos = -0.207f;
    private const float rightBranchPos = 0.207f;

    private Transform nextPos;
    private void Start()
    {
        nextPos = startPos;

        InstantiateTrunks();
        InstantiateBranches();
    }
    private void InstantiateTrunks()
    {
        foreach (var trunk in trunks)
        {
            Instantiate(trunk, nextPos.position, Quaternion.identity);
            nextPos.position += new Vector3(0, offset, 0);
        }
    }
    private void InstantiateBranches()
    {
        var newPos = startPos;

        for (int i = 0; i < Random.Range(2, 5); i++)
        {
            Instantiate(leftBranch.gameObject, leftBranch.position, Quaternion.identity);
            
        }
    }
}
