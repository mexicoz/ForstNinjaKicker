using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Timer : MonoBehaviour
    {
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private CharacterBehavior characterBeh;

        private const float seconds = 30;
        private void OnEnable()
        {
            uiHandler.OnStartTimer += StarStamina;
        }
        private void OnDisable()
        {
            uiHandler.OnStartTimer -= StarStamina;
        }      
       
        public void StarStamina()
        {
            StartCoroutine(TimerProcess());
        }
        private IEnumerator TimerProcess()
        {
            float animationTime = 0f;
            while (animationTime < seconds)
            {
                animationTime += Time.deltaTime;
                float lerpValue = animationTime / seconds;
                uiHandler.ScoreSlider.value = Mathf.Lerp(0, 1, lerpValue);
                yield return null;
            }
            characterBeh.Dead();
        }          
    }
}