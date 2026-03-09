using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SignInSystem : MonoBehaviour
{
    [System.Serializable]
    public class SignInDay
    {
        public GameObject dayObject;      // 当天的GameObject
        public Text dayText;               // 天数文本 (child 0)
        public Text rewardText;             // 奖励文本 (child 1)
        public Button signButton;           // 签到按钮 (child 2)
        public Text buttonText;             // 按钮上的文字

        [HideInInspector] public bool hasSigned;  // 是否已签到
    }

    public SignInDay[] signDays = new SignInDay[6]; // 6天

    public Text timerText;                  // 显示倒计时的文本
    public Text totalCoinsText;              // 显示总金币的文本
    public OpenBag openBag;                  // 引用OpenBag来更新金币

    private int currentDay = 0;              // 当前可以签到的天数（0-5）
    private float timer = 0f;                 // 计时器
    private const float UNLOCK_TIME = 30f;    // 每30秒解锁一天
    private int totalCoins = 0;               // 总获得金币

    private bool isInitialized = false;       // 是否已初始化

    void Start()
    {
        InitializeSignInSystem();
        LoadDataFromJson();
        UpdateAllUI();
    }

    void InitializeSignInSystem()
    {
        // 为每一天设置UI组件
        for (int i = 0; i < signDays.Length; i++)
        {
            if (signDays[i].dayObject == null) continue;

            // 获取子物体组件
            Transform dayTransform = signDays[i].dayObject.transform;

            // child 0: 天数文本
            if (dayTransform.childCount > 0)
            {
                signDays[i].dayText = dayTransform.GetChild(0).GetComponent<Text>();
                if (signDays[i].dayText != null)
                {
                    signDays[i].dayText.text = "第" + (i + 1) + "天";
                }
            }

            // child 1: 奖励文本
            if (dayTransform.childCount > 1)
            {
                signDays[i].rewardText = dayTransform.GetChild(1).GetComponent<Text>();
                if (signDays[i].rewardText != null)
                {
                    int reward = GetRewardByDay(i);
                    signDays[i].rewardText.text = "获得" + reward + "金币";
                }
            }

            // child 2: 按钮
            if (dayTransform.childCount > 2)
            {
                signDays[i].signButton = dayTransform.GetChild(2).GetComponent<Button>();
                if (signDays[i].signButton != null)
                {
                    // 获取按钮上的文本
                    signDays[i].buttonText = signDays[i].signButton.GetComponentInChildren<Text>();

                    // 添加点击事件
                    int dayIndex = i; // 避免闭包问题
                    signDays[i].signButton.onClick.AddListener(() => OnSignInButtonClick(dayIndex));
                }
            }
        }

        isInitialized = true;
    }

    // 从JsonManager加载数据
    void LoadDataFromJson()
    {
        if (JsonManager.Instance.curPlayerData != null)
        {
            var data = JsonManager.Instance.curPlayerData;

            // 加载签到状态
            for (int i = 0; i < signDays.Length && i < data.signInDays.Length; i++)
            {
                signDays[i].hasSigned = data.signInDays[i];
            }

            // 加载当前解锁的天数和计时器
            currentDay = data.signInCurrentDay;
            timer = data.signInTimer;
            totalCoins = data.signInTotalCoins;

            Debug.Log($"签到数据已加载: 当前第{currentDay}天, 计时器{timer}, 总金币{totalCoins}");
        }
    }

    // 保存数据到JsonManager
    void SaveDataToJson()
    {
        if (JsonManager.Instance.curPlayerData != null)
        {
            var data = JsonManager.Instance.curPlayerData;

            // 保存签到状态
            for (int i = 0; i < signDays.Length; i++)
            {
                if (i < data.signInDays.Length)
                {
                    data.signInDays[i] = signDays[i].hasSigned;
                }
            }

            // 保存当前解锁的天数和计时器
            data.signInCurrentDay = currentDay;
            data.signInTimer = timer;
            data.signInTotalCoins = totalCoins;
            data.signInLastSaveTime = System.DateTime.Now.Ticks;

            Debug.Log("签到数据已保存到JsonManager");
        }
    }

    void Update()
    {
        if (!isInitialized) return;

        // 如果还有天数未解锁
        if (currentDay < signDays.Length)
        {
            timer += Time.deltaTime;

            // 更新倒计时显示
            float remainingTime = UNLOCK_TIME - timer;
            if (remainingTime < 0) remainingTime = 0;

            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);

            if (timerText != null)
            {
                timerText.text = string.Format("下一签到解锁: {0:00}:{1:00}", minutes, seconds);
            }

            // 解锁下一天
            if (timer >= UNLOCK_TIME)
            {
                UnlockNextDay();
            }
        }
        else
        {
            if (timerText != null)
            {
                timerText.text = "所有天数已解锁";
            }
        }
    }

    void UnlockNextDay()
    {
        if (currentDay < signDays.Length)
        {
            currentDay++;
            timer = 0f;
            UpdateAllUI();
            SaveDataToJson(); // 保存进度

            Debug.Log("解锁第" + (currentDay + 1) + "天");
        }
    }

    void OnSignInButtonClick(int dayIndex)
    {
        // 检查是否可以签到
        if (CanSignIn(dayIndex))
        {
            // 标记为已签到
            signDays[dayIndex].hasSigned = true;

            // 获得金币
            int reward = GetRewardByDay(dayIndex);
            totalCoins += reward;

            // 更新OpenBag中的金币
            if (openBag != null)
            {
                openBag.Add_coin(reward);
            }

            // 更新UI
            UpdateDayUI(dayIndex);
            UpdateTotalCoinsUI();

            // 保存数据
            SaveDataToJson();

            Debug.Log("第" + (dayIndex + 1) + "天签到成功，获得" + reward + "金币");
        }
    }

    bool CanSignIn(int dayIndex)
    {
        // 已签到的不可以再签
        if (signDays[dayIndex].hasSigned)
            return false;

        // 只有当前解锁的天数可以签到
        if (dayIndex > currentDay)
            return false;

        // 需要按顺序签到（必须先签前面的天）
        for (int i = 0; i < dayIndex; i++)
        {
            if (!signDays[i].hasSigned)
                return false;
        }

        return true;
    }

    int GetRewardByDay(int day)
    {
        // 第1天10，第2天20，第3天30，第4天40，第5天50，第6天60
        return (day + 1) * 10;
    }

    void UpdateAllUI()
    {
        for (int i = 0; i < signDays.Length; i++)
        {
            UpdateDayUI(i);
        }
        UpdateTotalCoinsUI();
    }

    void UpdateDayUI(int dayIndex)
    {
        if (dayIndex >= signDays.Length) return;

        SignInDay day = signDays[dayIndex];

        if (day.signButton == null) return;

        // 根据状态设置按钮
        if (day.hasSigned)
        {
            // 已签到状态
            day.signButton.interactable = false;
            if (day.buttonText != null)
                day.buttonText.text = "已签到";

            // 可以改变按钮颜色
            ColorBlock colors = day.signButton.colors;
            colors.normalColor = Color.gray;
            day.signButton.colors = colors;
        }
        else if (dayIndex > currentDay)
        {
            // 未到时间状态
            day.signButton.interactable = false;
            if (day.buttonText != null)
                day.buttonText.text = "未解锁";
        }
        else
        {
            // 可以签到状态
            // 检查前面的天数是否都已签到
            bool canSign = true;
            for (int i = 0; i < dayIndex; i++)
            {
                if (!signDays[i].hasSigned)
                {
                    canSign = false;
                    break;
                }
            }

            if (canSign)
            {
                day.signButton.interactable = true;
                if (day.buttonText != null)
                    day.buttonText.text = "签到";

                // 恢复按钮颜色
                ColorBlock colors = day.signButton.colors;
                colors.normalColor = Color.white;
                day.signButton.colors = colors;
            }
            else
            {
                day.signButton.interactable = false;
                if (day.buttonText != null)
                    day.buttonText.text = "需先签前面";
            }
        }
    }

    void UpdateTotalCoinsUI()
    {
        if (totalCoinsText != null)
        {
            totalCoinsText.text = "签到总金币: " + totalCoins;
        }
    }

    // 重置签到（用于测试）
    public void ResetSignIn()
    {
        for (int i = 0; i < signDays.Length; i++)
        {
            signDays[i].hasSigned = false;
        }

        currentDay = 0;
        timer = 0f;
        totalCoins = 0;

        UpdateAllUI();
        SaveDataToJson();

        Debug.Log("签到系统已重置");
    }

    // 测试用：立即解锁所有天数
    public void UnlockAllDays()
    {
        currentDay = signDays.Length;
        timer = 0f;
        UpdateAllUI();
        SaveDataToJson();
    }

    // 手动保存（可以在游戏退出时调用）
    void OnApplicationQuit()
    {
        SaveDataToJson();
    }

    // 当物体被销毁时保存
    void OnDestroy()
    {
        SaveDataToJson();
    }
}