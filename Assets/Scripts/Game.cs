using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class Game : MonoBehaviour
    {
        public ClickHandler ClickHandler { get; private set; }
        public CharacterBehavior CharacterBehavior { get; private set; }
        public UIHandler UiHandler { get; private set; }

        public List<TrunkBehavior> spawnedTrunks = new List<TrunkBehavior>();
        public Action OnInstanceNextTrunk;
        public Action OnRestartToSpawn;

        private int trunksItterator;

        public void SetClickHandler(ClickHandler clickHandler)
        {
            ClickHandler = clickHandler;
            ClickHandler.OnLeft += LeftBehavior;
            ClickHandler.OnRight += RightBehavior;
        }
        public void SetCharacterBehavior(CharacterBehavior characterBehavior)
        {
            CharacterBehavior = characterBehavior;
            CharacterBehavior.OnDead += DeadPlayer;
        }
        public void SetUiHandler(UIHandler uiHandler)
        {
            UiHandler = uiHandler;
        }
        private void OnDisable()
        {
            ClickHandler.OnLeft -= LeftBehavior;
            ClickHandler.OnRight -= RightBehavior;
            CharacterBehavior.OnDead -= DeadPlayer;
        }       
        public void SubscribeTrunks()
        {
            ClickHandler.OnLeft += spawnedTrunks[trunksItterator].LeftBehavior;
            ClickHandler.OnRight += spawnedTrunks[trunksItterator].RightBehavior;
        } 
        private void UnsubsribeTrunks()
        {
            ClickHandler.OnLeft -= spawnedTrunks[trunksItterator].LeftBehavior;
            ClickHandler.OnRight -= spawnedTrunks[trunksItterator].RightBehavior;
        }
        private void DeadPlayer()
        {
            UiHandler.SetVisibilityDefeat();
        }
        public void RestartPlayer()
        {
            CharacterBehavior.InitPlayerPosition();
        }
        public void TrunkBehavior()
        {
            UiHandler.Counter.SetScore(1);
            spawnedTrunks[trunksItterator].isForced = true;
            OffsetTrunks();            
            UnsubsribeTrunks();
            trunksItterator++;
            SubscribeTrunks();
            OnInstanceNextTrunk?.Invoke();
        } 
        private void RightBehavior()
        {
            CharacterBehavior.SetPlayerPosition(true);
            TrunkBehavior();
        }
        private void LeftBehavior()
        {
            CharacterBehavior.SetPlayerPosition(false);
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