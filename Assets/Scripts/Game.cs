using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private ClickHandler clickHandler;
        [SerializeField] private CharacterBehavior characterBehavior;
        [SerializeField] private UIHandler uiHandler;

        public List<TrunkBehavior> spawnedTrunks = new List<TrunkBehavior>();
        public Action OnInstanceNextTrunk;
        public Action OnRestartToSpawn;

        private int trunksItterator;

        private void OnEnable()
        {
            clickHandler.OnLeft += LeftBehavior;
            clickHandler.OnRight += RightBehavior;
            characterBehavior.OnDead += DeadPlayer;
            uiHandler.OnRestart += ClearAll;
        }

        private void OnDisable()
        {
            clickHandler.OnLeft -= LeftBehavior;
            clickHandler.OnRight -= RightBehavior;
            characterBehavior.OnDead -= DeadPlayer;
            uiHandler.OnRestart -= ClearAll;
        }
        public void ClearAll()
        {
            foreach (var item in spawnedTrunks)
            {
                Destroy(item.gameObject);
            }
            trunksItterator = 0;
            spawnedTrunks.Clear();
            OnRestartToSpawn?.Invoke();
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
        private void DeadPlayer()
        {
            uiHandler.SetVisibilityDefeat(true);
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
        private void RightBehavior()
        {
            characterBehavior.SetPlayerPosition(true);
            IncreaseTrunksItterator();
        }
        private void LeftBehavior()
        {
            characterBehavior.SetPlayerPosition(false);
            IncreaseTrunksItterator();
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