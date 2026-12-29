using Scenes.classes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace interfaces
{
    public abstract class AbstractItem : MonoBehaviour, IDroppable
    {
        Rigidbody _rb;
        private bool _droppable = false;
        private bool _canDestroy = true;

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
            Util.EnsureInitialized(_rb, "rigidbody");
        }
        
        public void PickUp(Transform holdPoint)
        {
            transform.SetParent(holdPoint);
            _rb.isKinematic = false;
        }

        public void Drop()
        {
            transform.SetParent(null); 
            _rb.isKinematic = true;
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