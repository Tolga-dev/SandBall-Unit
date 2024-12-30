using UnityEngine;
using UnityEngine.Serialization;
using Vector3 = UnityEngine.Vector3;

namespace Script
{
    public class TouchController : MonoBehaviour
    {
        public BooleanOperation booleanOperation;
        public Camera camera;
        private void FixedUpdate()
        {
            if (Input.GetKey(KeyCode.Mouse0))
            {
                var ray = camera.ScreenPointToRay(Input.mousePosition);

                if (!Physics.Raycast(ray, out var hit)) return;
                
                if(hit.transform.CompareTag($"Row"))
                    SendTouchPosition(hit.transform.localPosition.y, PositionNormalize(Input.mousePosition));
            }
        }

        private void SendTouchPosition(float hitObjectPosY, Vector3 removerPos)
        {
            transform.position = new Vector3(removerPos.x, removerPos.y, transform.position.z);
            booleanOperation.SearchObject(hitObjectPosY);
        }

        private Vector3 PositionNormalize(Vector3 mPos)
        {
            mPos.z = camera.WorldToScreenPoint(transform.position).z;
            return camera.ScreenToWorldPoint(mPos);
        }
    }
}
