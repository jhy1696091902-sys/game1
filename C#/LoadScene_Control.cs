using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene_Control : MonoBehaviour
{
    public GameObject Camobj, Playerobj, BagUIobj;


    public GameObject bgm;
    void Start()
    {
        SceneManager.LoadScene(1);
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(bgm);
        DontDestroyOnLoad(Playerobj);
        DontDestroyOnLoad(Camobj);
        DontDestroyOnLoad(BagUIobj);
        InvokeRepeating("Set_pos", 0.1f, 0.1f);
    }
    public void Set_pos()
    {
        if (SceneManager.GetActiveScene().name == "lv1" && !GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos)
        {

            GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos = true;
            Playerobj.transform.localPosition = GameObject.Find("Scenepos").transform.localPosition;
            GameObject obj = GameObject.Find("Black").transform.GetChild(1).gameObject;
            Destroy(obj, 1);
        }
        if (SceneManager.GetActiveScene().name == "lv2" && !GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos)
        {

            GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos = true;
            Playerobj.transform.localPosition = GameObject.Find("Scenepos").transform.localPosition;
            GameObject obj = GameObject.Find("Black").transform.GetChild(1).gameObject;
            Destroy(obj, 1);
        }
        if (SceneManager.GetActiveScene().name == "lv3" && !GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos)
        {

            GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos = true;
            Playerobj.transform.localPosition = GameObject.Find("Scenepos").transform.localPosition;
            GameObject obj = GameObject.Find("Black").transform.GetChild(1).gameObject;
            Destroy(obj, 1);
        }
        if (SceneManager.GetActiveScene().name == "lv4" && !GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos)
        {

            GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos = true;
            Playerobj.transform.localPosition = GameObject.Find("Scenepos").transform.localPosition;
            GameObject obj = GameObject.Find("Black").transform.GetChild(1).gameObject;
            Destroy(obj, 1);
        }

        if (SceneManager.GetActiveScene().name == "lv5" && !GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos)
        {

            GameObject.Find("Scenepos").GetComponent<ScenePos>().Is_pos = true;
            Playerobj.transform.localPosition = GameObject.Find("Scenepos").transform.localPosition;
            GameObject obj = GameObject.Find("Black").transform.GetChild(1).gameObject;
            Destroy(obj, 1);
        }

    }


    void Update()
    {

        if (SceneManager.GetActiveScene().name == "StartUI"|| SceneManager.GetActiveScene().name == "lv6")
        {
            if (Playerobj.activeInHierarchy)
            {
                BagUIobj.SetActive(false);
                Playerobj.SetActive(false);
                Camobj.SetActive(false);
            }
        }
        else
        {


            if (SceneManager.GetActiveScene().name == "lv1")
            {
                if (!Playerobj.activeInHierarchy)
                {
                    BagUIobj.SetActive(false);
                    Playerobj.SetActive(true);
                    Camobj.SetActive(true);
                }
            }

            if (SceneManager.GetActiveScene().name == "lv2")
            {
                if (!Playerobj.activeInHierarchy)
                {
                    BagUIobj.SetActive(false);
                    Playerobj.SetActive(true);
                    Camobj.SetActive(true);
                }
            }

            if (SceneManager.GetActiveScene().name == "lv3")
            {
                if (!Playerobj.activeInHierarchy)
                {
                    BagUIobj.SetActive(true);
                    Playerobj.SetActive(true);
                    Camobj.SetActive(true);
                }
            }
            if (SceneManager.GetActiveScene().name == "lv4")
            {
                if (!Playerobj.activeInHierarchy)
                {
                    BagUIobj.SetActive(true);
                    Playerobj.SetActive(true);
                    Camobj.SetActive(true);
                }
            }
            if (SceneManager.GetActiveScene().name == "lv5")
            {
                if (!Playerobj.activeInHierarchy)
                {
                    BagUIobj.SetActive(false);
                    Playerobj.SetActive(true);
                    Camobj.SetActive(true);
                }
            }


        }
    }
}
