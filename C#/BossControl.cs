using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BossControl : MonoBehaviour
{
    public GameObject monsterPre;
    public GameObject[] points;

    public mstate2 my_state = mstate2.XunLuo;

    public float hp = 0.25f;
    public Image HpIma;

    Animator m_ani;

    NavMeshAgent m_agent;

    GameObject m_player;

    public bool Isattack = false;
    public bool IsStart = false;
    private bool IsShoot = false;
    public GameObject EndUI;
    void Start()
    {
        m_ani = this.GetComponent<Animator>();

        m_agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

        m_player = GameObject.FindGameObjectWithTag("Player");
    }

    public void ACreatemonster()
    {
        GameObject[] monster = GameObject.FindGameObjectsWithTag("enemy");
        int index = points.Length - monster.Length;
        Debug.Log(index);

        //创建小怪
        for (int i = 0; i < index; i++)
        {
            GameObject monstemp = GameObject.Instantiate(monsterPre);
            monsterPre.transform.localPosition= points[i].transform.localPosition;
            Debug.Log(i);
            i++;
        }
        //取消攻击
        m_agent.ResetPath();
        m_ani.SetBool("attack", false);
        Isattack = false;
    }

    public void Aattack()
    {
        //旋转攻击
        Isattack = true;
    }
    public void Shoot()
    {
        //扣除玩家血量
        m_player.GetComponent<PlayerControl>().CutHp();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            if (other.gameObject.GetComponent<BoxCollider>().enabled)
            {
                HpIma.fillAmount -= hp;
                if (HpIma.fillAmount <= 0)
                {
                    GameObject[] Allmonster = GameObject.FindGameObjectsWithTag("enemy");
                    for (int i = 0; i < Allmonster.Length; i++)
                    {
                        Destroy(Allmonster[i]);
                    }
                    EndUI.SetActive(true);
                    Destroy(gameObject);
                }
            }
           
        }
    }
    void RotateTo()
    {
        Vector3 targetdir = m_player.transform.position - transform.position;

        Vector3 newDir = Vector3.RotateTowards(transform.forward, targetdir, 5 * Time.deltaTime, 0.0f);

        transform.rotation = Quaternion.LookRotation(newDir);
    }
    // Update is called once per frame
    void Update()
    {
        m_player = GameObject.FindGameObjectWithTag("Player");

        if (m_player == null)
        {
            return;
        }

        if (Isattack)
        {
            m_ani.SetBool("attack", true);
            m_agent.SetDestination(m_player.transform.position);
        }

        if (Vector3.Distance(transform.position, m_player.transform.position) < 20&&!IsStart)
        {
            IsStart = true;
            InvokeRepeating("ACreatemonster", 0, 20);
            InvokeRepeating("Aattack", 10, 20);
        }
        if (Vector3.Distance(transform.position, m_player.transform.position) < 2&&!IsShoot&& Isattack)
        {
            IsShoot = true;
            InvokeRepeating("Shoot", 0.5f, 0.5f);
        }
        if (Vector3.Distance(transform.position, m_player.transform.position) >2 && IsShoot)
        {
            IsShoot = false;
            CancelInvoke("Shoot");
        }
        RotateTo();

    }
}
