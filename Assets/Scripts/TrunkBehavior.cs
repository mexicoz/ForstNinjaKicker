using UnityEngine;

namespace Assets.Scripts
{
    public class TrunkBehavior : MonoBehaviour
    {
        private Rigidbody2D rb;
        private bool isForceRigh;
        private bool isForceLeft;
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }
        private void FixedUpdate()
        {
            if (isForceRigh)
            {
                rb.AddForce(-transform.right * 0.5f, ForceMode2D.Impulse);
            }
            if (isForceLeft)
            {
                rb.AddForce(transform.right * 0.5f, ForceMode2D.Impulse);
            }
        }
        public void RightBehavior()
        {
            rb.simulated = true;
            isForceRigh = true;
        }
        public void LeftBehavior()
        {
            rb.simulated = true;
            isForceLeft = true;
        }
    }
}