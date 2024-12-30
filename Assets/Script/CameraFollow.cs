using UnityEngine;

namespace Script
{
    public class CameraFollow : MonoBehaviour
    {
        private Transform _ballTransform;
        private float _offsetY;

        void Start()
        {
            _ballTransform = GameObject.Find("BallCameraOfset").transform;
            _offsetY = transform.position.y - _ballTransform.position.y;
        }
        void LateUpdate()
        {
            if(_ballTransform.gameObject.activeSelf)
                transform.position = new Vector3(transform.position.x, _ballTransform.position.y + _offsetY, transform.position.z);
        }
    }
}
