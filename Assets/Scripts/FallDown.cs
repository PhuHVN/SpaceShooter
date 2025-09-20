using UnityEngine;

public class FallDown : MonoBehaviour
{
    public float fallSpeed = 3.0f;
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

  
}
