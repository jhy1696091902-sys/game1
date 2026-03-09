using DM;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PlayerControl : MonoBehaviour
{

    public Image hp;
    private bool IsAttack = false;
    public GameObject AudGet, bagUI, Attack_aud;

    public Text huizhang_text;

    public int huizhang_Num;


    public OpenBag obg;

    public GameObject Arrowpre;
    public GameObject Arrowpos;

    public Image sikll1, skill2;

    public GameObject LoseUI;

    public GameObject jianpre;
    public GameObject jianpos;

    public Image tili;
    public GameObject gouhuo;
    public Image levelima;//等级
    public float levelnum = 1;
    public Text leveltext;
    public GameObject wushizhufu;

    // 新增：三个技能的特效预制体
    public GameObject skillCEffect;  // C键技能特效
    public GameObject skillVEffect;  // V键技能特效
    public GameObject skillREffect;  // R键技能特效

    // 新增：技能参数
    public float skillRange = 5f;        // 技能范围
    public float skillDamage_C = 0.3f;   // C技能伤害值（对应EnemyControl的HpIma.fillAmount）
    public float skillDamage_V = 0.4f;   // V技能伤害值
    public float skillDamage_R = 0.6f;   // R技能伤害值

    public float skillCD_C = 3f;         // C技能冷却时间
    public float skillCD_V = 5f;         // V技能冷却时间
    public float skillCD_R = 8f;         // R技能冷却时间

    // 新增：冷却时间计时器
    public float currentCD_C = 0f;
    public float currentCD_V = 0f;
    public float currentCD_R = 0f;

    // 新增：技能冷却图片（用于UI显示）
    public Image skillC_CDImage;
    public Image skillV_CDImage;
    public Image skillR_CDImage;



    // 在类中添加这个方法，用于加载玩家数据
    public void LoadPlayerData(JsonManager.PlayerData data)
    {
        // 加载血量
        hp.fillAmount = data.playerHP;

        // 加载等级和经验
        levelnum = data.playerLevel;
        levelima.fillAmount = data.playerExp;
        leveltext.text = "Lv" + levelnum;

        // 加载体力
        tili.fillAmount = data.playerStamina;

        // 加载技能冷却
        currentCD_C = data.skillCD_C;
        currentCD_V = data.skillCD_V;
        currentCD_R = data.skillCD_R;
    }

    // 获取当前玩家数据（用于保存）
    public JsonManager.PlayerData GetPlayerData()
    {
        // 这个方法会在保存时被调用，但我们现在直接用SaveData方法
        return null;
    }

    void Start()
    {
        InvokeRepeating("ASkill", 0.01f, 0.01f);
        InvokeRepeating("Addtili", 0.02f, 0.02f);

        var playerData = JsonManager.Instance.curPlayerData;
        levelnum = playerData.level;
        leveltext.text = "Lv" + levelnum;
    }
    public void AddHp()
    {
        levelima.fillAmount += (0.5f / levelnum);
        hp.fillAmount += 0.1f;
        if (levelima.fillAmount >= 1)
        {
            levelnum++;
            levelima.fillAmount = 0;
            leveltext.text = "Lv" + levelnum;
            wushizhufu.SetActive(true);
            Invoke("Aclose", 2);
        }
    }
    public void Aclose()
    {
        wushizhufu.SetActive(false);
    }
    public void ALoadSCene(string name)
    {
        SceneManager.LoadScene(name);
    }
    public void SetAttack()
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
        IsAttack = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "rock")
        {
            CutHp();
            Destroy(other.gameObject);
        }


    }
    private void OnTriggerStay(Collider other)
    {
        if (other.name == "gouhuo")
        {
            gouhuo.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.name == "gouhuo")
        {
            gouhuo.SetActive(false);
        }
    }
    public void Addtili()
    {
        tili.fillAmount += 0.001f;
    }


    public void ASkill()
    {
        sikll1.fillAmount -= 0.002f;
        skill2.fillAmount -= 0.001f;
    }
    public void CutHp()
    {
        //扣血
        hp.fillAmount -= 0.05f;
        if (hp.fillAmount <= 0)
        {
            //失败
            hp.fillAmount = 1;
            Time.timeScale = 0;
            LoseUI.SetActive(true);
        }
    }

    public void Afuhuo()
    {
        Time.timeScale = 1;
        LoseUI.SetActive(false);
    }
    public void ALoad(string name)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(name);
    }

    // 新增：更新冷却时间
    void UpdateCooldowns()
    {
        if (currentCD_C > 0)
        {
            currentCD_C -= Time.deltaTime;
            if (skillC_CDImage != null)
                skillC_CDImage.fillAmount = currentCD_C / skillCD_C;
        }
        else if (skillC_CDImage != null)
            skillC_CDImage.fillAmount = 0;

        if (currentCD_V > 0)
        {
            currentCD_V -= Time.deltaTime;
            if (skillV_CDImage != null)
                skillV_CDImage.fillAmount = currentCD_V / skillCD_V;
        }
        else if (skillV_CDImage != null)
            skillV_CDImage.fillAmount = 0;

        if (currentCD_R > 0)
        {
            currentCD_R -= Time.deltaTime;
            if (skillR_CDImage != null)
                skillR_CDImage.fillAmount = currentCD_R / skillCD_R;
        }
        else if (skillR_CDImage != null)
            skillR_CDImage.fillAmount = 0;
    }

    // 新增：C键技能 - 红色球形AOE
    void CastSkillC()
    {
        // 播放特效
        if (skillCEffect != null)
        {
            GameObject effect = Instantiate(skillCEffect, transform.position, Quaternion.identity);
         
            Destroy(effect, 2f);
        }

        // 检测范围内的敌人（普通敌人和Boss）
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, skillRange);
        foreach (var hitCollider in hitColliders)
        {
            // 对普通敌人造成伤害
            if (hitCollider.CompareTag("enemy") || hitCollider.CompareTag("Enemy"))
            {
                EnemyControl enemy = hitCollider.GetComponent<EnemyControl>();
                if (enemy != null)
                {
                    enemy.HpIma.fillAmount -= skillDamage_C;
                    Debug.Log("C技能击中敌人：" + hitCollider.name + "，剩余血量：" + enemy.HpIma.fillAmount);

                    // 检查敌人是否死亡
                    if (enemy.HpIma.fillAmount <= 0 && !enemy.isdead)
                    {
                        enemy.isdead = true;
                        enemy.llcl?.Asetnum();
                        Instantiate(enemy.AudDie);

                        if (enemy.Gifts != null)
                        {
                            enemy.Gifts.transform.SetParent(null);
                            enemy.Gifts.SetActive(true);
                        }

                        GameObject.Find("PlayerCanvas").GetComponent<OpenBag>()?.Add_coin(30);
                        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControl>()?.AddHp();

                        Destroy(hitCollider.gameObject);
                    }
                }
            }

            // 对Boss造成伤害
            if (hitCollider.CompareTag("boss"))
            {
                BossControl boss = hitCollider.GetComponent<BossControl>();
                if (boss != null)
                {
                    boss.HpIma.fillAmount -= skillDamage_C;
                    Debug.Log("boss：" + hitCollider.name + "，剩余血量：" + boss.HpIma.fillAmount);

                    // 检查Boss是否死亡
                    if (boss.HpIma.fillAmount <= 0)
                    {
                        GameObject[] Allmonster = GameObject.FindGameObjectsWithTag("enemy");
                        for (int i = 0; i < Allmonster.Length; i++)
                        {
                            Destroy(Allmonster[i]);
                        }
                        boss.EndUI.SetActive(true);
                        Destroy(hitCollider.gameObject);
                    }
                }
            }

            // 击碎岩石
            if (hitCollider.tag == "rock")
            {
                Destroy(hitCollider.gameObject);
            }
        }
    }

    // 新增：V键技能 - 蓝色球形AOE（带击飞效果）
    void CastSkillV()
    {
        // 播放特效
        if (skillVEffect != null)
        {
            GameObject effect = Instantiate(skillVEffect, transform.position, Quaternion.identity);
          
            Destroy(effect, 2f);
        }

        // 检测范围内的敌人
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, skillRange);
        foreach (var hitCollider in hitColliders)
        {
            // 对普通敌人造成伤害
            if (hitCollider.CompareTag("enemy") || hitCollider.CompareTag("Enemy"))
            {
                EnemyControl enemy = hitCollider.GetComponent<EnemyControl>();
                if (enemy != null)
                {
                    enemy.HpIma.fillAmount -= skillDamage_V;
                    Debug.Log("V技能击中敌人：" + hitCollider.name + "，剩余血量：" + enemy.HpIma.fillAmount);

                    // 击飞效果
                    Rigidbody enemyRigidbody = hitCollider.GetComponent<Rigidbody>();
                    if (enemyRigidbody != null)
                    {
                        Vector3 knockbackDir = (hitCollider.transform.position - transform.position).normalized;
                        enemyRigidbody.AddForce(knockbackDir * 10f + Vector3.up * 5f, ForceMode.Impulse);
                    }

                    // 检查敌人是否死亡
                    if (enemy.HpIma.fillAmount <= 0 && !enemy.isdead)
                    {
                        enemy.isdead = true;
                        enemy.llcl?.Asetnum();
                        Instantiate(enemy.AudDie);

                        if (enemy.Gifts != null)
                        {
                            enemy.Gifts.transform.SetParent(null);
                            enemy.Gifts.SetActive(true);
                        }

                        GameObject.Find("PlayerCanvas").GetComponent<OpenBag>()?.Add_coin(30);
                        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControl>()?.AddHp();

                        Destroy(hitCollider.gameObject);
                    }
                }
            }

            // 对Boss造成伤害
            if (hitCollider.CompareTag("boss"))
            {
                BossControl boss = hitCollider.GetComponent<BossControl>();
                if (boss != null)
                {
                    boss.HpIma.fillAmount -= skillDamage_V;
                    Debug.Log("V技能击中Boss：" + hitCollider.name + "，剩余血量：" + boss.HpIma.fillAmount);

                    // 检查Boss是否死亡
                    if (boss.HpIma.fillAmount <= 0)
                    {
                        GameObject[] Allmonster = GameObject.FindGameObjectsWithTag("enemy");
                        for (int i = 0; i < Allmonster.Length; i++)
                        {
                            Destroy(Allmonster[i]);
                        }
                        boss.EndUI.SetActive(true);
                        Destroy(hitCollider.gameObject);
                    }
                }
            }
        }
    }

    // 新增：R键技能 - 绿色球形AOE（大范围+回血）
    void CastSkillR()
    {
        // 播放特效
        if (skillREffect != null)
        {
            GameObject effect = Instantiate(skillREffect, transform.position, Quaternion.identity);
          
            Destroy(effect, 2f);
        }

        // 给自己回血
        hp.fillAmount += 0.2f;
        if (hp.fillAmount > 1) hp.fillAmount = 1;

        // 检测范围内的敌人（更大范围）
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, skillRange * 1.5f);
        foreach (var hitCollider in hitColliders)
        {
            // 对普通敌人造成伤害
            if (hitCollider.CompareTag("enemy") || hitCollider.CompareTag("Enemy"))
            {
                EnemyControl enemy = hitCollider.GetComponent<EnemyControl>();
                if (enemy != null)
                {
                    enemy.HpIma.fillAmount -= skillDamage_R;
                    Debug.Log("R技能击中敌人：" + hitCollider.name + "，剩余血量：" + enemy.HpIma.fillAmount);

                    // 强力击飞
                    Rigidbody enemyRigidbody = hitCollider.GetComponent<Rigidbody>();
                    if (enemyRigidbody != null)
                    {
                        Vector3 knockbackDir = (hitCollider.transform.position - transform.position).normalized;
                        enemyRigidbody.AddForce(knockbackDir * 20f + Vector3.up * 8f, ForceMode.Impulse);
                    }

                    // 检查敌人是否死亡
                    if (enemy.HpIma.fillAmount <= 0 && !enemy.isdead)
                    {
                        enemy.isdead = true;
                        enemy.llcl?.Asetnum();
                        Instantiate(enemy.AudDie);

                        if (enemy.Gifts != null)
                        {
                            enemy.Gifts.transform.SetParent(null);
                            enemy.Gifts.SetActive(true);
                        }

                        GameObject.Find("PlayerCanvas").GetComponent<OpenBag>()?.Add_coin(30);
                        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControl>()?.AddHp();

                        Destroy(hitCollider.gameObject);
                    }
                }
            }

            // 对Boss造成伤害
            if (hitCollider.CompareTag("boss"))
            {
                BossControl boss = hitCollider.GetComponent<BossControl>();
                if (boss != null)
                {
                    boss.HpIma.fillAmount -= skillDamage_R;
                    Debug.Log("R技能击中Boss：" + hitCollider.name + "，剩余血量：" + boss.HpIma.fillAmount);

                    // 检查Boss是否死亡
                    if (boss.HpIma.fillAmount <= 0)
                    {
                        GameObject[] Allmonster = GameObject.FindGameObjectsWithTag("enemy");
                        for (int i = 0; i < Allmonster.Length; i++)
                        {
                            Destroy(Allmonster[i]);
                        }
                        boss.EndUI.SetActive(true);
                        Destroy(hitCollider.gameObject);
                    }
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 更新冷却时间
        UpdateCooldowns();

        if (gouhuo.activeInHierarchy)
        {
            hp.fillAmount += (Time.deltaTime * 0.02f);
        }


        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (Input.GetKeyDown(KeyCode.Z) && sikll1.fillAmount <= 0)
        {
            sikll1.fillAmount = 1;
            GameObject obj = Instantiate(Arrowpre);
            obj.transform.SetParent(Arrowpos.transform);
            obj.transform.localPosition = Arrowpos.transform.localPosition;
            obj.transform.localEulerAngles = new Vector3(0, 0, 0);
            obj.transform.SetParent(null);

        }

        if (Input.GetKeyDown(KeyCode.X) && skill2.fillAmount <= 0)
        {
            skill2.fillAmount = 1;
            GameObject obj = Instantiate(jianpre);
            obj.transform.SetParent(jianpos.transform);
            obj.transform.localPosition = jianpos.transform.localPosition;
            obj.transform.localEulerAngles = new Vector3(0, 0, 0);
            obj.transform.SetParent(null);

        }

        // C键技能
        if (Input.GetKeyDown(KeyCode.C) && currentCD_C <= 0)
        {
            CastSkillC();
            currentCD_C = skillCD_C;
        }

        // V键技能
        if (Input.GetKeyDown(KeyCode.V) && currentCD_V <= 0)
        {
            CastSkillV();
            currentCD_V = skillCD_V;
        }

        // R键技能
        if (Input.GetKeyDown(KeyCode.R) && currentCD_R <= 0)
        {
            CastSkillR();
            currentCD_R = skillCD_R;
        }

        if (tili.fillAmount >= 0.05f)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                tili.fillAmount -= 0.05f;
                if (!IsAttack)
                {
                    if (bagUI.activeInHierarchy)
                    {
                        //如果背包已打开，则无法攻击
                        return;
                    }
                    gameObject.GetComponent<BoxCollider>().enabled = true;
                    IsAttack = true;
                    if (gameObject.GetComponent<ControlManager>().enabled)
                    {
                        Instantiate(Attack_aud);
                    }
                    Invoke("SetAttack", 0.5f);
                }
            }
        }

    }

    // 新增：可视化技能范围（用于调试）
    void OnDrawGizmosSelected()
    {
        // C/V技能范围 - 红色/蓝色（相同范围）
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, skillRange);

        // R技能范围 - 绿色（更大范围）
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, skillRange * 1.5f);
    }
}