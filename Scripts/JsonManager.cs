using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ToolManager;
public class JsonManager : Singleton<JsonManager>
{
    [System.Serializable]
    public class PlayerData
    {
        // 基础数据
        public int coinNumber;
        public int level;
        public int npcLevel;
        public List<int> equipment = new List<int>();

        // 玩家状态数据
        public float playerHP;           // 玩家当前血量
        public float playerMaxHP = 1f;    // 玩家最大血量
        public float playerExp;           // 当前经验值
        public float playerLevel;         // 玩家等级
        public float playerStamina;       // 体力值

        // 技能冷却状态
        public float skillCD_C;
        public float skillCD_V;
        public float skillCD_R;

        // 武器相关
        public List<int> ownedWeapons = new List<int>();
        public int currentWeaponIndex;

        // 任务进度
        public int currentQuestEnemyCount;
        public int questTargetCount;

        // 游戏设置
        public float masterVolume = 1f;
        public float musicVolume = 1f;
        public float sfxVolume = 1f;

        // 位置信息
        public float posX;
        public float posY;
        public float posZ;
        public string currentScene;

        // 新增：签到系统数据
        public bool[] signInDays = new bool[6];      // 6天的签到状态
        public int signInCurrentDay;                  // 当前解锁的天数
        public float signInTimer;                      // 签到计时器
        public int signInTotalCoins;                   // 签到获得的总金币
        public long signInLastSaveTime;                // 上次保存时间（用于离线计算）
    }

    public PlayerData curPlayerData;

    // 保存数据到文件
    public void SaveData(int coinNumberInfo, int levelInfo, int npcLevelInfo, List<int> equipmentInfo,
                        float playerHP, float playerLevel, float playerExp, float playerStamina,
                        float skillCD_C, float skillCD_V, float skillCD_R,
                        List<int> ownedWeapons, int currentWeaponIndex,
                        int currentQuestEnemyCount, int questTargetCount,
                        float masterVolume, float musicVolume, float sfxVolume,
                        float posX = 0, float posY = 0, float posZ = 0, string sceneName = "",
                        // 签到系统参数
                        bool[] signInDays = null, int signInCurrentDay = 0, float signInTimer = 0, int signInTotalCoins = 0)
    {
        // 创建数据对象
        PlayerData playerData = new PlayerData
        {
            coinNumber = coinNumberInfo,
            level = levelInfo,
            npcLevel = npcLevelInfo,
            equipment = equipmentInfo,

            playerHP = playerHP,
            playerLevel = playerLevel,
            playerExp = playerExp,
            playerStamina = playerStamina,

            skillCD_C = skillCD_C,
            skillCD_V = skillCD_V,
            skillCD_R = skillCD_R,

            ownedWeapons = ownedWeapons,
            currentWeaponIndex = currentWeaponIndex,

            currentQuestEnemyCount = currentQuestEnemyCount,
            questTargetCount = questTargetCount,

            masterVolume = masterVolume,
            musicVolume = musicVolume,
            sfxVolume = sfxVolume,

            posX = posX,
            posY = posY,
            posZ = posZ,
            currentScene = sceneName,

            // 签到数据
            signInDays = signInDays ?? new bool[6],
            signInCurrentDay = signInCurrentDay,
            signInTimer = signInTimer,
            signInTotalCoins = signInTotalCoins,
            signInLastSaveTime = System.DateTime.Now.Ticks
        };

        string json = JsonUtility.ToJson(playerData, true);

        // 确保目录存在
        string path = Application.streamingAssetsPath + "/playerData.json";
        string directory = System.IO.Path.GetDirectoryName(path);
        if (!System.IO.Directory.Exists(directory))
        {
            System.IO.Directory.CreateDirectory(directory);
        }

        // 写入文件
        System.IO.File.WriteAllText(path, json);
        Debug.Log("游戏数据已保存到: " + path);
    }

    // 重载方法，方便调用
    public void SaveData(PlayerControl player, LevelControl level, OpenBag bag,
                        float masterVolume = 1f, float musicVolume = 1f, float sfxVolume = 1f,
                        float posX = 0, float posY = 0, float posZ = 0, string sceneName = "",
                        // 签到系统参数
                        bool[] signInDays = null, int signInCurrentDay = 0, float signInTimer = 0, int signInTotalCoins = 0)
    {
        // 安全地获取当前武器索引
        int currentWeaponIndex = 0;

        if (bag != null && bag.Now_weaponbtn != null)
        {
            currentWeaponIndex = GetWeaponIndexFromButton(bag.Now_weaponbtn, bag.wuqi_btn);
        }

        SaveData(
            bag != null ? bag.coin_num : 0,
            player != null ? (int)player.levelnum : 1,
            level != null ? level.level : 1,
            bag != null ? bag.getWeapon : new List<int>(),
            player != null ? player.hp.fillAmount : 1f,
            player != null ? player.levelnum : 1f,
            player != null ? player.levelima.fillAmount : 0f,
            player != null ? player.tili.fillAmount : 1f,
            player != null ? player.currentCD_C : 0f,
            player != null ? player.currentCD_V : 0f,
            player != null ? player.currentCD_R : 0f,
            bag != null ? bag.getWeapon : new List<int>(),
            currentWeaponIndex,
            level != null ? level.enemynum : 0,
            level != null ? GetQuestTargetCount(level.level) : 5,
            masterVolume, musicVolume, sfxVolume,
            posX, posY, posZ, sceneName,
            signInDays, signInCurrentDay, signInTimer, signInTotalCoins
        );
    }

    // 从按钮安全地获取武器索引
    int GetWeaponIndexFromButton(GameObject button, GameObject[] wuqi_btn)
    {
        if (button == null || wuqi_btn == null) return 0;

        // 方法1：在wuqi_btn数组中查找
        for (int i = 0; i < wuqi_btn.Length; i++)
        {
            if (wuqi_btn[i] != null && wuqi_btn[i] == button)
            {
                return i;
            }
        }

        // 方法2：尝试从按钮名称解析
        string buttonName = button.name;

        // 移除 "(Clone)" 后缀
        if (buttonName.Contains("(Clone)"))
        {
            buttonName = buttonName.Replace("(Clone)", "");
        }

        // 尝试直接解析为整数
        if (int.TryParse(buttonName, out int index))
        {
            return index;
        }

        // 方法3：从按钮名称中提取数字
        string[] parts = buttonName.Split('_');
        foreach (string part in parts)
        {
            if (int.TryParse(part, out int num))
            {
                return num;
            }
        }

        Debug.LogWarning($"无法解析武器索引 from button: {buttonName}，使用默认值0");
        return 0;
    }

    // 获取任务目标数量
    int GetQuestTargetCount(int level)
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

    // 新建游戏
    public void NewData()
    {
        curPlayerData = new PlayerData
        {
            coinNumber = 0,
            level = 1,
            npcLevel = 1,
            equipment = new List<int>(),

            playerHP = 1f,
            playerMaxHP = 1f,
            playerLevel = 1f,
            playerExp = 0f,
            playerStamina = 1f,

            skillCD_C = 0f,
            skillCD_V = 0f,
            skillCD_R = 0f,

            ownedWeapons = new List<int>(),
            currentWeaponIndex = 0,

            currentQuestEnemyCount = 0,
            questTargetCount = 5,

            masterVolume = 1f,
            musicVolume = 1f,
            sfxVolume = 1f,

            posX = 0,
            posY = 0,
            posZ = 0,
            currentScene = "Level1",

            // 签到数据初始化
            signInDays = new bool[6],
            signInCurrentDay = 0,
            signInTimer = 0f,
            signInTotalCoins = 0,
            signInLastSaveTime = System.DateTime.Now.Ticks
        };

        Debug.Log("创建新游戏数据");
    }

    // 加载数据
    public void LoadData()
    {
        string path = Application.streamingAssetsPath + "/playerData.json";

        if (System.IO.File.Exists(path))
        {
            string jsonData = System.IO.File.ReadAllText(path);
            curPlayerData = JsonUtility.FromJson<PlayerData>(jsonData);

            // 兼容旧存档：如果没有签到数据，初始化
            if (curPlayerData.signInDays == null || curPlayerData.signInDays.Length != 6)
            {
                curPlayerData.signInDays = new bool[6];
            }

            // 计算离线时间
            CalculateOfflineTime();

            Debug.Log("游戏数据已加载");
        }
        else
        {
            Debug.LogWarning("没有找到存档文件，创建新游戏");
            NewData();
        }
    }

    // 新增：计算离线时间
    void CalculateOfflineTime()
    {
        if (curPlayerData.signInLastSaveTime > 0)
        {
            long nowTicks = System.DateTime.Now.Ticks;
            long elapsedTicks = nowTicks - curPlayerData.signInLastSaveTime;
            System.TimeSpan elapsedTime = new System.TimeSpan(elapsedTicks);

            float offlineSeconds = (float)elapsedTime.TotalSeconds;
            Debug.Log($"离线时间: {offlineSeconds} 秒");

            // 根据离线时间更新签到计时器
            if (curPlayerData.signInCurrentDay < 6)
            {
                curPlayerData.signInTimer += offlineSeconds;

                // 计算解锁了多少天
                const float UNLOCK_TIME = 30f;
                int daysToUnlock = Mathf.FloorToInt(curPlayerData.signInTimer / UNLOCK_TIME);

                if (daysToUnlock > 0)
                {
                    curPlayerData.signInCurrentDay = Mathf.Min(curPlayerData.signInCurrentDay + daysToUnlock, 6);
                    curPlayerData.signInTimer = curPlayerData.signInTimer % UNLOCK_TIME;

                    Debug.Log($"离线解锁了 {daysToUnlock} 天，当前第 {curPlayerData.signInCurrentDay} 天");
                }
            }
        }

        // 更新最后保存时间
        curPlayerData.signInLastSaveTime = System.DateTime.Now.Ticks;
    }

    // 检查存档是否存在
    public bool HasSaveData()
    {
        string path = Application.streamingAssetsPath + "/playerData.json";
        return System.IO.File.Exists(path);
    }

    // 删除存档
    public void DeleteSaveData()
    {
        string path = Application.streamingAssetsPath + "/playerData.json";
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
            Debug.Log("存档已删除");
        }
    }

    void Start()
    {
        // 可以在游戏启动时自动加载
        // LoadData();
    }
}