using Scenes;
using Unity.VisualScripting;
using UnityEngine;

public class DropOffZone : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Interactable"))
        {
            if (other.gameObject.TryGetComponent(out Keycard keycard))
            {
                Debug.Log(" ----- KEYCARD DEPOSITED ----- ");
                keycard.RequestDestroy();
            }
        }
    }
}