using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Timer : MonoBehaviour
    {
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private CharacterBehavior characterBeh;

        private const float StaminaSpeed = 0.0001f;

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
            var isFullTime = false;
            float value = 0;
            while (!isFullTime)
            {
                yield return null;
                value += StaminaSpeed;
                uiHandler.SetSliderValue(value);
                if (uiHandler.ScoreSlider.value == uiHandler.ScoreSlider.maxValue)
                {
                    isFullTime = true;
                    characterBeh.Dead();
                }
            }
        }
    }
}