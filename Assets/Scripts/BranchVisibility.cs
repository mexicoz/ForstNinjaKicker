using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class BranchVisibility : MonoBehaviour
    {
        [SerializeField] private List<GameObject> branches = new List<GameObject>();

        private void Start()
        {
            SetBranchVisible();
        }
        public void SetBranchVisible()
        {
            foreach (GameObject go in branches)
            {
                go.SetActive(false);
            }
            var index = Random.Range(0, branches.Count);

            branches[index].SetActive(true);
        }       
    }
}