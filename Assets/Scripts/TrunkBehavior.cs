using UnityEngine;

namespace Assets.Scripts
{
    public class TrunkBehavior : MonoBehaviour
    {
        private Rigidbody2D rb;
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }      
        public void RightBehavior()
        {
            rb.simulated = true;
            rb.AddForce(-transform.right * 5f, ForceMode2D.Impulse);
            rb.AddTorque(2, ForceMode2D.Impulse);
        }
        public void LeftBehavior()
        {
            rb.simulated = true;
            rb.AddForce(transform.right * 5f, ForceMode2D.Impulse);
            rb.AddTorque(-2, ForceMode2D.Impulse);
        }
    }
}