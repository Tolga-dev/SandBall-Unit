using UnityEngine;

namespace Script
{
    public class CarController : MonoBehaviour
    {
        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag($"Ball"))
            {
                collision.gameObject.SetActive(false);
            }
        }
    }
}
