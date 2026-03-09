using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    public GameObject bulletPerfab;
    public float attackTimer=3f;
    public bool isAutoAttack = false;
    public List<Vector3> dirs=new List<Vector3>();
    // Start is called before the first frame update
    void Start()
    {
        if (isAutoAttack) {
            StartCoroutine(ShootAutoBullet());
        }
       
    }

    //自动发射子弹
    public IEnumerator ShootAutoBullet() {

        while (true)
        {
            for (var i = 0; i < dirs.Count; i++)
            {
                var go = GameObject.Instantiate(bulletPerfab, null);
                go.transform.position = this.transform.position+new Vector3(0,1,0);
                go.GetComponent<Bullet>().dir = dirs[i];
               
            }
            yield return new WaitForSeconds(attackTimer);
        }
    }


    public void ShootBullet()
    {


        for (var i = 0; i < dirs.Count; i++)
        {
            var go = GameObject.Instantiate(bulletPerfab, null);
            go.transform.position = this.transform.position;
            go.GetComponent<Bullet>().dir = dirs[i];
          
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
