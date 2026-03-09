using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Longjuanfeng : MonoBehaviour
{
    public GameObject m_player;
    private bool IsShoot = false;

    public NavMeshAgent m_agent;
    void Start()
    {
        m_agent=gameObject.GetComponent<NavMeshAgent>();
        Destroy(gameObject, 5);
    }
    public void Shoot()
    {
        //扣除玩家血量
        m_player.GetComponent<PlayerControl>().CutHp();
    }
    // Update is called once per frame
    void Update()
    {
        m_player = GameObject.FindGameObjectWithTag("Player");

        m_agent.SetDestination(m_player.transform.position);

        if (Vector3.Distance(transform.position, m_player.transform.position) < 2 && !IsShoot)
        {
            IsShoot = true;
            InvokeRepeating("Shoot", 0.5f, 0.5f);
        }
        if (Vector3.Distance(transform.position, m_player.transform.position) > 2 && IsShoot)
        {
            IsShoot = false;
            CancelInvoke("Shoot");
        }
    }
}
