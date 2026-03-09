using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartNPC : MonoBehaviour
{
    public GameObject StartTalk;
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            StartTalk.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            StartTalk.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
