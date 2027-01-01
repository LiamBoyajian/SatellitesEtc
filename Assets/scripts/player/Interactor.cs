using System.Collections.Generic;
using System.Collections.ObjectModel;
using abstracts;
using library;
using Scenes.classes;
using Unity.VisualScripting;
using UnityEngine;

namespace player
{
    public class Interactor : MonoBehaviour
    {
        public Camera cam;
        public GameObject holdPoint;
        public ScaledFloat InteractReach = new(3.5f);
        public AbstractItem HeldItem = null;

        public LayerMask InteractableLayers;

        void Start()
        {
            Util.EnsureInitialized(InteractableLayers, "InteractableLayers");
        }

        public bool Interact()
        {
            if (HeldItem is not null)
            {
                var placementRay = Physics.Raycast(cam.transform.position,cam.transform.forward,out RaycastHit hit, InteractReach);
                Vector3 dropPos = cam.transform.position;
                if (!placementRay)
                {
                    dropPos　+= cam.transform.forward;
                }
                else
                {
                    dropPos = hit.point - cam.transform.forward * .2f; 
                }
                HeldItem.Drop(dropPos);
                HeldItem = null;
                return false;
            }
            var ray = Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit raycastHit, InteractReach, InteractableLayers);
            if (!ray) return false;
            if (raycastHit.collider?.gameObject.TryGetComponent(out AbstractItem item) ?? false)
            {
                HeldItem = item;
                item.PickUp(holdPoint.transform);
            }

            return true;
        }

        public bool HoldingItem()
        {
            return HeldItem is not null;
        }
    }
    
}