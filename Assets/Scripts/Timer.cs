using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Timer : MonoBehaviour
    {
        public UIHandler UiHandler {  get; private set; }
        public ClickHandler ClickHandler { get; private set; }
        public CharacterBehavior CharacterBeh { get; private set; }

        private const float seconds = 3;
        private const float increace = 0.1f;
        private float CurrentTime;

        public void SetUiHandler(UIHandler handler)
        {
            UiHandler = handler;
        }
        public void SetClickHandler(ClickHandler handler)
        {
            ClickHandler = handler;
            ClickHandler.OnLeft += StarStamina;
            ClickHandler.OnRight += StarStamina;
        }
        public void SetCharacterBeh(CharacterBehavior characterBehavior)
        {
            CharacterBeh = characterBehavior;
            CharacterBeh.OnDead += StopTimer;
        }
        private void OnDisable()
        {
            ClickHandler.OnLeft -= StarStamina;
            ClickHandler.OnRight -= StarStamina;
        }   
        private void StopTimer()
        {
            StopAllCoroutines();
        }
        public void StarStamina()
        {
            StopTimer();
            StartCoroutine(TimerProcess());
        }
        private IEnumerator TimerProcess()
        {
            var StartTime = UiHandler.ScoreSlider.value;
            CurrentTime = StartTime + increace;
            while (StartTime < seconds)
            {
                StartTime += Time.deltaTime;
                float lerpValue = StartTime / seconds;
                UiHandler.ScoreSlider.value = Mathf.Lerp(CurrentTime, 0, lerpValue);
                yield return null;
            }
            CharacterBeh.Dead();
        }          
    }
}