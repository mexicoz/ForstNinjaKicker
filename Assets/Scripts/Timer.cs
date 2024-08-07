using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Timer : MonoBehaviour
    {
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private ClickHandler clickHandler;
        [SerializeField] private CharacterBehavior characterBeh;

        private const float seconds = 3;
        private const float increace = 0.1f;
        private float CurrentTime;
        private void OnEnable()
        {
            clickHandler.OnLeft += StarStamina; 
            clickHandler.OnRight += StarStamina;
        }
        private void OnDisable()
        {
            clickHandler.OnLeft -= StarStamina;
            clickHandler.OnRight -= StarStamina;
        }   
        public void StarStamina()
        {
            StopAllCoroutines();
            StartCoroutine(TimerProcess());
        }
        private IEnumerator TimerProcess()
        {
            var StartTime = uiHandler.ScoreSlider.value;
            CurrentTime = StartTime + increace;
            while (StartTime < seconds)
            {
                StartTime += Time.deltaTime;
                float lerpValue = StartTime / seconds;
                uiHandler.ScoreSlider.value = Mathf.Lerp(CurrentTime, 0, lerpValue);
                yield return null;
            }
            characterBeh.Dead();
        }          
    }
}