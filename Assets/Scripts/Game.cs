using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private ClickHandler clickHandler;
        public List<TrunkBehavior> spawnedTrunks = new List<TrunkBehavior>();
        public Action OnInstanceNextTrunk;

        private int trunksItterator;

        private void OnEnable()
        {
            clickHandler.OnLeft += IncreaseTrunksItterator;
            clickHandler.OnRight += IncreaseTrunksItterator;
        }
        private void OnDisable()
        {
            clickHandler.OnLeft -= IncreaseTrunksItterator;
            clickHandler.OnRight -= IncreaseTrunksItterator;
        }
        public void SubscribeTrunks()
        {
            clickHandler.OnLeft += spawnedTrunks[trunksItterator].LeftBehavior;
            clickHandler.OnRight += spawnedTrunks[trunksItterator].RightBehavior;
        } 
        private void UnsubsribeTrunks()
        {
            clickHandler.OnLeft -= spawnedTrunks[trunksItterator].LeftBehavior;
            clickHandler.OnRight -= spawnedTrunks[trunksItterator].RightBehavior;
        }
        public void IncreaseTrunksItterator()
        {
            spawnedTrunks[trunksItterator].isForced = true;
            OffsetTrunks();
            UnsubsribeTrunks();
            trunksItterator++;
            SubscribeTrunks();
            OnInstanceNextTrunk?.Invoke();
        }   
        public void OffsetTrunks()
        {
            foreach (var item in spawnedTrunks)
            {
                item.SetNewPosition();
            }
        }
    }
}