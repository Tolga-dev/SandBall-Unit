using System.Collections;
using Parabox.CSG;
using UnityEngine;
using UnityEngine.Serialization;


namespace Script
{
    public class BooleanOperation : MonoBehaviour
    {
        public Transform rows;

         public void SearchObject(float hitPosY)
        {
            foreach (Transform child in rows)
            {
                if (child.gameObject.activeSelf)
                {
                    float distance = System.Math.Abs(child.transform.localPosition.y - hitPosY);
                    if (distance <= 0.5f)
                    {
                        StartCoroutine(BooleanObject(child.gameObject));
                    }
                }
            }
        }

        private IEnumerator BooleanObject(GameObject objects)
        {
            objects.SetActive(false);
            CSG_Model result = Boolean.Subtract(objects.transform.GetChild(0).gameObject, gameObject);

            yield return new WaitForFixedUpdate();
            
            GameObject composite = new GameObject();
            GameObject parentObject = new GameObject();
            
            parentObject.transform.SetParent(rows);
            parentObject.transform.position = objects.transform.position;
            
            composite.AddComponent<MeshFilter>().sharedMesh = result.mesh;
            composite.AddComponent<MeshRenderer>().sharedMaterials = result.materials.ToArray();
            composite.AddComponent<MeshCollider>();
            
            parentObject.name = objects.name;
            parentObject.tag = objects.tag;
            composite.transform.SetParent(parentObject.transform);
            
            parentObject.AddComponent<BoxCollider>();
            parentObject.GetComponent<BoxCollider>().size = new UnityEngine.Vector3(4,0.5f,1);
            parentObject.GetComponent<BoxCollider>().isTrigger = true;
        }
    }
}
