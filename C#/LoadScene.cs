using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void AloadScene(string name)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(name);
    }


    public void isLoadSence(bool isLoad)
    {
        if (isLoad)
        {
            JsonManager.Instance.LoadData();
        }
        else {
            JsonManager.Instance.NewData();
        }
       
    }
    public void Aexit()
    {
        Application.Quit();
    }
    void Update()
    {
        
    }
}
