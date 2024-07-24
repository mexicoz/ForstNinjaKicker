using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class Counter : MonoBehaviour
    {
        public int Score { get; private set; }
        
        public Action<int> OnSetScore;
        public void SetScore(int value)
        {
            Score += value;
            OnSetScore?.Invoke(Score);
        }
    }
}