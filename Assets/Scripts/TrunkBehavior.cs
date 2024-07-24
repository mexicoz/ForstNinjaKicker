using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class TrunkBehavior : MonoBehaviour
    {
        private Rigidbody2D rb;
        private Vector3 offsetTarget = new Vector3(0, 1.558f, 0);
        private bool isTranslate;
        public bool isForced;
        private Vector3 newPos;
        private const float speedOffset = 10;
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }
        private void Update()
        {
            if (isForced) return;            
            if (isTranslate) Offset();
        }
        public void RightBehavior()
        {
            SetBool(true);
            rb.AddForce(-transform.right * 5f, ForceMode2D.Impulse);
            rb.AddTorque(2, ForceMode2D.Impulse);
        }
        public void LeftBehavior()
        {
            SetBool(true);
            rb.AddForce(transform.right * 5f, ForceMode2D.Impulse);
            rb.AddTorque(-2, ForceMode2D.Impulse);
        }
        public void SetNewPosition()
        {
            newPos = newPos = transform.position - offsetTarget;
            isTranslate = true;
        }
        private void SetBool(bool value)
        {
            rb.simulated = value;
        }
        public void Offset()
        {
            transform.position = Vector3.MoveTowards(transform.position, newPos, speedOffset * Time.deltaTime);
            if (transform.position.y <= newPos.y)
            {
                isTranslate = false;
            }
        }
        public void DestroyTrunk()
        {
            if (!isForced) return;
            StartCoroutine(DestroyProcess());
        }
        private IEnumerator DestroyProcess()
        {
            yield return new WaitForSeconds(2);
            Destroy(gameObject);
        }
    }
}