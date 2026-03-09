using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public Vector3 dir;
    public float speed = 10f;
    public bool canDes = false;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject, 10f);
        Invoke("IsDes",1f);
    }

    public void IsDes() {

        canDes = true;
    }

    //×Óµ¯ÒÆ¶¯
    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed*dir * Time.deltaTime, Space.Self);
    }


    public void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            other.GetComponent<PlayerControl>().CutHp();
         
        }

        if(canDes)
        Destroy(this.gameObject);
       
    
    }

}
