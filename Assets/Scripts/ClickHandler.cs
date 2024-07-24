using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class ClickHandler : MonoBehaviour
    {
        [SerializeField] Button rightButton;
        [SerializeField] Button leftButton;

        public Action OnRight;
        public Action OnLeft;
        private void OnEnable()
        {
            rightButton.onClick.AddListener(RightBehavior);
            leftButton.onClick.AddListener(LeftBehavior);
        }

        private void LeftBehavior()
        {
            OnLeft?.Invoke();
            StartCoroutine(InteractProcess(leftButton));
        }

        private void RightBehavior()
        {
            OnRight?.Invoke();
            StartCoroutine(InteractProcess(rightButton));
        }
        private IEnumerator InteractProcess(Button button)
        {
            button.interactable = false;
            yield return new WaitForSeconds(0.3f);
            button.interactable = true;
        }
    }
}