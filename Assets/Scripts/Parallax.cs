using System.Collections;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float speed = 0.5f;
    private Material mat;
    private float offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        offset += speed * Time.deltaTime;
        mat.SetTextureOffset("_MainTex", new Vector2(0, offset));
    }

    public IEnumerator SpeedUp()
    {
        speed += 0.5f;
        yield return new WaitForSeconds(5);
        speed -= 0.5f;
    }
}
