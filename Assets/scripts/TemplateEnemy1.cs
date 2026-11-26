using UnityEngine;

namespace Scenes
{
    public class TemplateEnemy1 : MonoBehaviour
    {
    
        public static float Amplitude = 5;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
        
            float x = Amplitude * Mathf.Sin( Time.time);
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
        }
    }
}
