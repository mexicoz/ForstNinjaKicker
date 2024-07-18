using System;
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
        }

        private void RightBehavior()
        {
            OnRight?.Invoke();
        }
    }
}