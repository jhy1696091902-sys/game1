using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public enum mstate2
{
    XunLuo,
    ZhuiZhu,
    GongJi,
    Dead,
    KuangBao,
}

public class EnemyControl : MonoBehaviour
{

    public mstate2 my_state = mstate2.XunLuo;


    Animator m_ani;

    NavMeshAgent m_agent;

    GameObject m_player;

    float m_movSpeed = 1.5f;

    public GameObject[] point;
    bool IsShoot = true;
    public float hp = 0.25f;
    public Image HpIma;
    public GameObject Gifts;
    public GameObject Audpre,AudDie;
    // Use this for initialization
    public LevelControl llcl;

    public float attackDis = 2f;
    public bool isdead = false;
    public GameObject bullet;
    void Start()
    {
        m_ani = this.GetComponent<Animator>();

        m_agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        m_agent.speed = m_movSpeed;

        m_player = GameObject.FindGameObjectWithTag("Player");
    }
    public void Shoot()
    {
        //扣除玩家血量
        m_player.GetComponent<PlayerControl>().CutHp();
        GameObject.Instantiate(Audpre);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (!other.gameObject.GetComponent<BoxCollider>().enabled)
            {
                Debug.Log("111");
                return;
            }
            

            if (other.gameObject.name == "Player1")
            {
                HpIma.fillAmount -= 0.25f;
            }
            if (other.gameObject.name == "Player2")
            {
                HpIma.fillAmount -= 0.4f;
            }

        }
        Debug.Log(other.gameObject.tag);
        if (other.gameObject.tag == "skill")
        {
            HpIma.fillAmount -= 0.3f;
        }

        if (HpIma.fillAmount <= 0&&!isdead)
        {
            isdead = true;
            llcl.Asetnum();
            GameObject.Instantiate(AudDie);
            if (Gifts != null)
            {
                Gifts.transform.SetParent(null);
                Gifts.SetActive(true);
            }
            GameObject.Find("PlayerCanvas").GetComponent<OpenBag>().Add_coin(30);
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControl>().AddHp();
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        m_player = GameObject.FindGameObjectWithTag("Player");
        switch (my_state)
        {
            case mstate2.XunLuo:
                m_ani.SetBool("run", false);

                m_ani.SetBool("attack", false);
                /*
                m_agent.SetDestination(point[index].transform.position);
                if (Vector3.Distance(transform.position, point[index].transform.position) <= 1)
                {
                    index++;

                    if (index == point.Length)
                    {
                        index = 0;
                    }
                    m_agent.SetDestination(point[index].transform.position);

                }
                */
                if (Vector3.Distance(transform.position, m_player.transform.position) < 15)
                {
                    my_state = mstate2.ZhuiZhu;
                    break;
                }

                break;
            case mstate2.ZhuiZhu:
                if (IsShoot == false)
                {
                    IsShoot = true;
                    CancelInvoke("Shoot");
                }

                m_ani.SetBool("run", true);
                m_ani.SetBool("attack", false);
                m_agent.SetDestination(m_player.transform.position);

                if (Vector3.Distance(transform.position, m_player.transform.position) > 15)
                {
                    my_state = mstate2.XunLuo;
                }

                if (Vector3.Distance(transform.position, m_player.transform.position) < attackDis)
                {
                    my_state = mstate2.GongJi;
                }

                break;
            case mstate2.GongJi:
                if (IsShoot)
                {
                    IsShoot = false;
                    InvokeRepeating("Shoot", 0.8f, 0.8f);
                }
                m_agent.ResetPath();
                m_ani.SetBool("attack", true);
                RotateTo();

                if (Vector3.Distance(transform.position, m_player.transform.position) > 15f)
                {
                    my_state = mstate2.XunLuo;
                }
                if (Vector3.Distance(transform.position, m_player.transform.position) > attackDis && Vector3.Distance(transform.position, m_player.transform.position) < 15f)
                {
                    my_state = mstate2.ZhuiZhu;
                }

                break;
            case mstate2.Dead:

                m_ani.SetBool("death", true);
                m_agent.ResetPath();
                Destroy(gameObject);
                //GameManager.Instance.SetScore(100);
                break;

            case mstate2.KuangBao:
                m_ani.SetBool("attack", false);
                m_agent.SetDestination(m_player.transform.position);
                if (Vector3.Distance(transform.position, m_player.transform.position) <= 3f)
                {
                    my_state = mstate2.GongJi;
                }
                break;
        }
    }


    void RotateTo()
    {
        Vector3 targetdir = m_player.transform.position - transform.position;

        Vector3 newDir = Vector3.RotateTowards(transform.forward, targetdir, 5 * Time.deltaTime, 0.0f);

        transform.rotation = Quaternion.LookRotation(newDir);
    }


    public void jianxue()
    {
        //  m_player.GetComponent<CharacterHealth>().Deal(100);
    }
}
