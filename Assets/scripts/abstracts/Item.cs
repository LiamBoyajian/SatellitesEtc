using Scenes.classes;
using UnityEngine;
using UnityEngine.UIElements;

namespace abstracts
{
    public abstract class AbstractItem : MonoBehaviour
    {
        private Rigidbody _rb;
        private Collider _collider;
        
        private bool _droppable = false;
        private bool _canDestroy = true;
        

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            Util.EnsureInitialized(_rb, "rigidbody");
            Util.EnsureInitialized(_collider, "collider");
        }
        
        public void PickUp(Transform holdPoint)
        {
            transform.SetParent(holdPoint);
            
            ToggleFields(true);
            
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            
        }

        public void Drop(Vector3? dropPoint = null)
        {
            transform.SetParent(null); 
            if (dropPoint is { } dp) transform.localPosition = dp;
            transform.localRotation = new  Quaternion(0,0,0,0);
            
            ToggleFields(false);
        }

        public void ToggleFields(bool held)
        {
            _rb.isKinematic = held;
            _droppable = held;
            _collider.enabled = !held;
        }

        public bool IsDroppable()
        {
            return _droppable;
        }
        
        public bool RequestDestroy()
        {
            if (!_canDestroy) return false;
            Destroy(gameObject);
            return true;
        }
    }
}