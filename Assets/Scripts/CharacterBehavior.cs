using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class CharacterBehavior : MonoBehaviour
    {
        [SerializeField] private Transform rightPoint;
        [SerializeField] private Transform leftPoint;
        [SerializeField] private Transform player;

        public void SetPlayerPosition(bool isRight)
        {
            if (isRight)
            {
                player.position = rightPoint.position;
            }
            else
            {
                player.position = leftPoint.position;
            }
        }
    }
}