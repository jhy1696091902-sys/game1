using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightControl : MonoBehaviour
{
    public Light lig;
    public float index = 0.04f;
    void Start()
    {
        InvokeRepeating("Aset", 1, 1);
    }
    public void Aset()
    {
        lig.intensity -= index;
        if (lig.intensity <= 0)
        {
            index = -0.04f;
        }
        if (lig.intensity >= 2.4)
        {
            index = 0.04f;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
