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
        }

        private void OnDisable()
        {
            clickHandler.OnLeft -= LeftBehavior;
            clickHandler.OnRight -= RightBehavior;
            characterBehavior.OnDead -= DeadPlayer;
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
            uiHandler.SetVisibilityDefeat();
        }
        public void RestartPlayer()
        {
            characterBehavior.InitPlayerPosition();
        }
        public void TrunkBehavior()
        {
            uiHandler.Counter.SetScore(1);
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
            TrunkBehavior();
        }
        private void LeftBehavior()
        {
            characterBehavior.SetPlayerPosition(false);
            TrunkBehavior();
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