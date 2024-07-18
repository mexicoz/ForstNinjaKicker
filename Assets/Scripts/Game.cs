using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private ClickHandler clickHandler;
        public List<TrunkBehavior> spawnedTrunks = new List<TrunkBehavior>();

        public void SubscribeTrunks()
        {
            clickHandler.OnLeft += spawnedTrunks[0].LeftBehavior;
            clickHandler.OnRight += spawnedTrunks[0].RightBehavior;
        }   
    }
}