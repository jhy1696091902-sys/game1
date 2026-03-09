using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelControl : MonoBehaviour
{
    public Text enemytext;
    public int enemynum;

    public int level = 1;

    public GameObject duihua1, tijiao1;
    public GameObject duihua2, tijiao2;
    public GameObject duihua3, tijiao3;
    public GameObject duihua4, tijiao4;
    public GameObject duihua5, tijiao5;
    public GameObject duihua6, tijiao6;
    public GameObject duihua7, tijiao7;

    public GameObject boss1, boss2, boss3, boss4, boss5, boss6, boss7;


    public GameObject PauseUI;

    public OpenBag bag;
    public PlayerControl player;

    void Start()
    {
        // 从JsonManager加载等级
        if (JsonManager.Instance.curPlayerData != null)
        {
            level = JsonManager.Instance.curPlayerData.npcLevel;

            // 加载任务进度
            enemynum = JsonManager.Instance.curPlayerData.currentQuestEnemyCount;

            // 根据等级和任务进度更新UI
            UpdateQuestUI();
        }
        else
        {
            level = JsonManager.Instance.curPlayerData.npcLevel;
        }
    }

    // 新增：更新任务UI
    void UpdateQuestUI()
    {
        int targetCount = GetQuestTargetCount();
        string enemyText = GetQuestText(level, enemynum, targetCount);
      //  enemytext.text = enemyText;

        // 根据等级激活对应的Boss
      //  ActivateBossByLevel();
    }

    // 新增：获取任务目标数量
    int GetQuestTargetCount()
    {
        switch (level)
        {
            case 1: return 5;
            case 2: return 5;
            case 3: return 10;
            case 4: return 1;
            case 5: return 5;
            case 6: return 5;
            case 7: return 1;
            default: return 5;
        }
    }

    // 新增：获取任务文本
    string GetQuestText(int level, int current, int target)
    {
        if (level == 4)
            return "BOSS:(" + current + "/" + target + ")";
        else if (level == 7)
            return "最终BOSS:(" + current + "/" + target + ")";
        else
            return "当前怪物数量:(" + current + "/" + target + ")";
    }

    // 新增：根据等级激活Boss
    void ActivateBossByLevel()
    {
        // 先关闭所有Boss
        boss1.SetActive(false);
        boss2.SetActive(false);
        boss3.SetActive(false);
        boss4.SetActive(false);
        boss5.SetActive(false);
        boss6.SetActive(false);
        boss7.SetActive(false);

        // 根据等级激活对应的Boss
        switch (level)
        {
            case 1: boss1.SetActive(true); break;
            case 2: boss2.SetActive(true); break;
            case 3: boss3.SetActive(true); break;
            case 4: boss4.SetActive(true); break;
            case 5: boss5.SetActive(true); break;
            case 6: boss6.SetActive(true); break;
            case 7: boss7.SetActive(true); break;
        }
    }

    public void Ajixu()
    {
        Time.timeScale = 1;
        PauseUI.SetActive(false);
    }

    public void ASaveData()
    {
        // 获取玩家位置
        Transform playerTransform = player.transform;

        // 获取当前场景名称
        string sceneName = SceneManager.GetActiveScene().name;

        // 查找签到系统
        SignInSystem signInSystem = FindObjectOfType<SignInSystem>();

        bool[] signInDays = null;
        int signInCurrentDay = 0;
        float signInTimer = 0f;
        int signInTotalCoins = 0;

        if (signInSystem != null)
        {
            // 从签到系统获取数据
            signInDays = new bool[signInSystem.signDays.Length];
            for (int i = 0; i < signInSystem.signDays.Length; i++)
            {
                signInDays[i] = signInSystem.signDays[i].hasSigned;
            }

            // 这里需要你根据实际情况获取这些值
            // 你可能需要在SignInSystem中添加公共属性来获取这些值
            // signInCurrentDay = signInSystem.currentDay;
            // signInTimer = signInSystem.timer;
            // signInTotalCoins = signInSystem.totalCoins;
        }

        // 调用JsonManager的SaveData方法，传入签到数据
        JsonManager.Instance.SaveData(
            player,
            this,
            bag,
            1f, 1f, 1f,
            playerTransform.position.x,
            playerTransform.position.y,
            playerTransform.position.z,
            sceneName,
            signInDays, signInCurrentDay, signInTimer, signInTotalCoins
        );

        Debug.Log("游戏已保存（包含签到数据）");
    }

    public void Aback()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void Aduihua()
    {
        int targetCount = GetQuestTargetCount();

        if (level == 1)
        {
            if (enemynum >= targetCount)
                tijiao1.SetActive(true);
            else
                duihua1.SetActive(true);
        }
        if (level == 2)
        {
            if (enemynum >= targetCount)
                tijiao2.SetActive(true);
            else
                duihua2.SetActive(true);
        }
        if (level == 3)
        {
            if (enemynum >= targetCount)
                tijiao3.SetActive(true);
            else
                duihua3.SetActive(true);
        }
        if (level == 4)
        {
            if (enemynum >= targetCount)
                tijiao4.SetActive(true);
            else
                duihua4.SetActive(true);
        }
        if (level == 5)
        {
            if (enemynum >= targetCount)
                tijiao5.SetActive(true);
            else
                duihua5.SetActive(true);
        }
        if (level == 6)
        {
            if (enemynum >= targetCount)
                tijiao6.SetActive(true);
            else
                duihua6.SetActive(true);
        }
        if (level == 7)
        {
            if (enemynum >= targetCount)
                tijiao7.SetActive(true);
            else
                duihua7.SetActive(true);
        }
    }

    public void Ajieshou()
    {
        //接受任务
        enemynum = 0;
        int targetCount = GetQuestTargetCount();

        if (level == 1)
        {
            boss1.SetActive(true);
            duihua1.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 2)
        {
            boss2.SetActive(true);
            duihua2.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 3)
        {
            boss3.SetActive(true);
            duihua3.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 4)
        {
            boss4.SetActive(true);
            duihua4.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 5)
        {
            boss5.SetActive(true);
            duihua5.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 6)
        {
            boss6.SetActive(true);
            duihua6.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 7)
        {
            boss7.SetActive(true);
            duihua7.SetActive(false);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }

        // 自动保存
        ASaveData();
    }

    public void Atijiao()
    {
        //提交任务，进入下一关
        level++;
        enemynum = 0;

        // 更新JsonManager中的npcLevel
        if (JsonManager.Instance.curPlayerData != null)
        {
            JsonManager.Instance.curPlayerData.npcLevel = level;
        }

        int targetCount = GetQuestTargetCount();

        if (level == 2)
        {
            tijiao1.SetActive(false);
            duihua2.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 3)
        {
            tijiao2.SetActive(false);
            duihua3.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 4)
        {
            tijiao3.SetActive(false);
            duihua4.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 5)
        {
            tijiao4.SetActive(false);
            duihua5.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 6)
        {
            tijiao5.SetActive(false);
            duihua6.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }
        if (level == 7)
        {
            tijiao6.SetActive(false);
            duihua7.SetActive(true);
            enemytext.text = GetQuestText(level, enemynum, targetCount);
        }

        // 自动保存
        ASaveData();
    }

    public void Asetnum()
    {
        enemynum++;
        int targetCount = GetQuestTargetCount();
        enemytext.text = GetQuestText(level, enemynum, targetCount);

        // 自动保存（可选）
        // ASaveData();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseUI.SetActive(true);
            Time.timeScale = 0;
        }

        // 添加快捷保存（F5）
        if (Input.GetKeyDown(KeyCode.F5))
        {
            ASaveData();
        }
    }
}