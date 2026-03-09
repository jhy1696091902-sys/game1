using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill2move : MonoBehaviour
{
    private float speed = 10;
    void Start()
    {
        Destroy(gameObject, 5);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ground")
        {
            speed = 0;
        }
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }
}
