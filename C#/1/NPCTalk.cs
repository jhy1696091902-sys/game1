using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCTalk : MonoBehaviour
{
    public GameObject TalkUI;

    public int index = 0;
    public GameObject Talktext;

    public GameObject Talkbtn, Overbtn;
    void Start()
    {
        
    }

    public void ATalk()
    {
        Talktext.transform.GetChild(index).gameObject.SetActive(false);
        index++;
        Talktext.transform.GetChild(index).gameObject.SetActive(true);

        if (index == Talktext.transform.childCount - 1)
        {
            Talkbtn.SetActive(false);
            Overbtn.SetActive(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            TalkUI.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            TalkUI.SetActive(false);
        }
    }
    void Update()
    {
        
    }
}
