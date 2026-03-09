using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public enum mstate3
{
    XunLuo,
    ZhuiZhu,
    GongJi,
}

public class Newboss : MonoBehaviour
{

    public mstate3 my_state = mstate3.XunLuo;


    Animator m_ani;

    NavMeshAgent m_agent;

    GameObject m_player;

    float m_movSpeed = 1.5f;
    bool IsShoot = true;
    public float hp = 0.25f;
    public Image HpIma;
    public GameObject Gifts;
    public GameObject Audpre, AudDie;
    // Use this for initialization

    public GameObject loongjuanfeng;

    public GameObject[] longjuanfengpos;
    public LevelControl llcl;

    public GameObject effect;
    void Start()
    {
        m_ani = this.GetComponent<Animator>();

        m_agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        m_agent.speed = m_movSpeed;

        m_player = GameObject.FindGameObjectWithTag("Player");
        InvokeRepeating("Createlongjuanf", 5, 8);
    }

    public void Createlongjuanf()
    {
        for (int i = 0; i < longjuanfengpos.Length; i++)
        {
            GameObject oj = Instantiate(loongjuanfeng);
            oj.transform.localPosition = longjuanfengpos[i].transform.localPosition;
        }
    }
    public void Shoot()
    {
        //扣除玩家血量
        m_player.GetComponent<PlayerControl>().CutHp();
        GameObject.Instantiate(Audpre);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "skill")
        {
            HpIma.fillAmount -= 0.03f;
        }
        if (other.gameObject.tag == "Player")
        {
            if (!other.gameObject.GetComponent<BoxCollider>().enabled)
            {
                return;
            }
            if (other.gameObject.name == "Player1")
            {
                HpIma.fillAmount -= 0.03f;
            }
            if (other.gameObject.name == "Player3")
            {
                HpIma.fillAmount -= 0.02f;
                Destroy(other.gameObject);
            }
            if (other.gameObject.name == "Player2")
            {
                HpIma.fillAmount -= 0.05f;
            }
            if (HpIma.fillAmount <= 0)
            {
                llcl.Asetnum();
                GameObject.Instantiate(AudDie);
                if (Gifts != null)
                {

                    Gifts.transform.SetParent(null);
                    Gifts.SetActive(true);
                }
                Destroy(gameObject);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        m_player = GameObject.FindGameObjectWithTag("Player");
        switch (my_state)
        {
            case mstate3.XunLuo:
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
                if (Vector3.Distance(transform.position, m_player.transform.position) < 100)
                {
                    my_state = mstate3.ZhuiZhu;
                    break;
                }

                break;
            case mstate3.ZhuiZhu:
                if (IsShoot == false)
                {
                    IsShoot = true;
                    CancelInvoke("Shoot");
                }

                m_ani.SetBool("run", true);
                m_ani.SetBool("attack", false);
                m_agent.SetDestination(m_player.transform.position);


                if (Vector3.Distance(transform.position, m_player.transform.position) < 2)
                {
                    my_state = mstate3.GongJi;
                }

                break;
            case mstate3.GongJi:
                if (IsShoot)
                {
                    IsShoot = false;
                    InvokeRepeating("Shoot", 0.6f, 1.2f);
                }
                m_agent.ResetPath();
                m_ani.SetBool("attack", true);
                RotateTo();

                effect.SetActive(false);
                effect.SetActive(true);
                if (Vector3.Distance(transform.position, m_player.transform.position) > 2)
                {
                    my_state = mstate3.ZhuiZhu;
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
