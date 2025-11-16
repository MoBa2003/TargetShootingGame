using UnityEngine;

public class SpawnTarget : MonoBehaviour
{
      private BoxCollider box;
  
      void Start()
      {
          box = GetComponent<BoxCollider>();
          
      }
  
      public Vector3 GetRandomPosition()
      {
          Vector3 center = transform.TransformPoint(box.center);
  
          float x = Random.Range(center.x - box.size.x * 0.5f * transform.lossyScale.x,
                                 center.x + box.size.x * 0.5f * transform.lossyScale.x);
  
          float z = Random.Range(center.z - box.size.z * 0.5f * transform.lossyScale.z,
                                 center.z + box.size.z * 0.5f * transform.lossyScale.z);
  
          float y = center.y+1.5f; 
  
          return new Vector3(x, y, z);
      }
}
