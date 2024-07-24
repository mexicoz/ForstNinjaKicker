using UnityEngine;

namespace Assets.Scripts
{
    public class StartData : MonoBehaviour
    {        
        public static StartData Instance;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
                return;
            }
            Destroy(this.gameObject);
        }

        public bool isStart;
    }
}