using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class CharacterBehavior : MonoBehaviour
    {
        [SerializeField] private Transform rightPoint;
        [SerializeField] private Transform leftPoint;
        [SerializeField] private Transform player;
        [SerializeField] private GameObject firstPose;
        [SerializeField] private GameObject secondPose;
        [SerializeField] private GameObject deadPose;

        private bool isDead;
        private void OnEnable()
        {
            player.gameObject.GetComponent<HitTrigger>().OnDead += Dead;
        }
        private void OnDisable()
        {
            player.gameObject.GetComponent<HitTrigger>().OnDead -= Dead;
        }

        private void Dead()
        {
            firstPose.SetActive(false);
            secondPose.SetActive(false);
            deadPose.SetActive(true);
        }

        public void SetPlayerPosition(bool isRight)
        {
            if (isDead) return;
            if (isRight)
            {
                player.position = rightPoint.position;
                player.localScale = rightPoint.localScale;
            }
            else
            {
                player.position = leftPoint.position;
                player.localScale = leftPoint.localScale;
            }
            StartCoroutine(SecondPosVisibility());
        }
        private IEnumerator SecondPosVisibility()
        {
            firstPose.SetActive(false);
            secondPose.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            firstPose.SetActive(true);
            secondPose.SetActive(false);
        }
    }
}