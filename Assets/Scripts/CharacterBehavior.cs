using System;
using System.Collections;
using System.Xml.Schema;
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

        public Action OnDead;
        private void OnEnable()
        {
            player.gameObject.GetComponent<HitTrigger>().OnDead += Dead;
        }
        //private void OnDisable()
        //{
        //    player.gameObject.GetComponent<HitTrigger>().OnDead -= Dead;
        //}
        private void Dead()
        {
            OnDead?.Invoke();
            isDead = true;
            firstPose.SetActive(false);
            secondPose.SetActive(false);
            deadPose.SetActive(true);
        }
        public void InitPlayerPosition()
        {
            isDead = false;
            firstPose.SetActive(true);
            secondPose.SetActive(false);
            deadPose.SetActive(false);
        }
        public void SetPlayerPosition(bool isRight)
        {
            var bc = player.gameObject.GetComponent<BoxCollider2D>();
            bc.enabled = false;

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
            StartCoroutine(SecondPosVisibility(bc));
        }
        private IEnumerator SecondPosVisibility(BoxCollider2D collider)
        {            
            firstPose.SetActive(false);
            secondPose.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            firstPose.SetActive(true);
            secondPose.SetActive(false);
            collider.enabled = true;
        }
    }
}