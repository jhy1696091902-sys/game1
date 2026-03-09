using DM;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class OpenBag : MonoBehaviour
{
    //打开关闭背包，替换武器，使用血瓶
    public GameObject bagpanel;

    public int coin_num;
    public Text coin_text;

    public GameObject[] Weapon_duihuanbtn;//兑换武器的按钮

    public GameObject[] yiduihuan_Image;//已兑换

    public GameObject[] wuqi_btn;//切换武器的按钮

    public GameObject[] wuqilan;//武器栏

    public GameObject wuqizhuangbei;//武器已装备栏

    public GameObject[] wuqi_setbtn;//切换武器的按钮，全部

    public GameObject Now_weaponbtn;

    public List<int> getWeapon = new List<int>();

    public GameObject[] Weapon_obj;//武器模型

    // 新增：武器图片显示
    public Image[] weaponSlotImages;      // 武器栏的Image组件（用于显示武器图标）
    public Sprite[] weaponSprites;         // 武器图标
    public Sprite emptySlotSprite;         // 空武器栏的默认图片

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        coin_text.text = coin_num.ToString();

        // 初始化武器栏图片
        ClearWeaponSlotImages();

        var data = JsonManager.Instance.curPlayerData;
        if (data != null)
        {
            Add_coin(data.coinNumber);

            // 加载武器
            for (var i = 0; i < data.equipment.Count; i++)
            {
                var index = data.equipment[i];

                // 设置武器按钮到武器栏
                wuqi_btn[index].transform.SetParent(wuqilan[i].transform);
                wuqi_btn[index].transform.localPosition = new Vector3(0, 0, 0);
                wuqi_btn[index].SetActive(true);

                // 设置武器栏图片
                if (weaponSlotImages != null && i < weaponSlotImages.Length)
                {
                    if (weaponSprites != null && index < weaponSprites.Length)
                    {
                        weaponSlotImages[i].sprite = weaponSprites[index];
                    }
                }

                // 记录已获得的武器
                if (!getWeapon.Contains(index))
                {
                    getWeapon.Add(index);
                }
            }
        }
    }

    // 新增：清空武器栏图片
    void ClearWeaponSlotImages()
    {
        if (weaponSlotImages != null)
        {
            for (int i = 0; i < weaponSlotImages.Length; i++)
            {
                if (weaponSlotImages[i] != null)
                {
                    weaponSlotImages[i].sprite = emptySlotSprite;
                }
            }
        }
    }

    //获得金币
    public void Add_coin(int index)
    {
        coin_num += index;
        coin_text.text = coin_num.ToString();

        int weaponNum = 100;

        //更新兑换按钮
        for (int i = 0; i < Weapon_duihuanbtn.Length; i++)
        {
            if (coin_num >= weaponNum)
            {
                Weapon_duihuanbtn[i].gameObject.SetActive(true);
            }
            weaponNum += 50;
        }
    }

    //扣除金币
    public void Cut_coin(int index)
    {
        coin_num -= index;
        coin_text.text = coin_num.ToString();
        int weaponNum = 100;

        //更新兑换按钮
        for (int i = 0; i < Weapon_duihuanbtn.Length; i++)
        {
            if (coin_num < weaponNum)
            {
                Weapon_duihuanbtn[i].gameObject.SetActive(false);
            }
            weaponNum += 50;
        }
    }

    //兑换武器
    public void Get_Weapon(int index)
    {
        yiduihuan_Image[index].SetActive(true);//设置已兑换

        int cost = 0;
        if (index == 0) cost = 100;
        if (index == 1) cost = 150;
        if (index == 2) cost = 200;
        if (index == 3) cost = 250;

        Cut_coin(cost);

        // 找到第一个空的武器栏
        for (int i = 0; i < wuqilan.Length; i++)
        {
            if (wuqilan[i].transform.childCount == 0)
            {
                // 设置武器按钮到武器栏
                wuqi_btn[index].transform.SetParent(wuqilan[i].transform);
                wuqi_btn[index].transform.localPosition = new Vector3(0, 0, 0);
                wuqi_btn[index].SetActive(true);

                // 设置武器栏图片
                if (weaponSlotImages != null && i < weaponSlotImages.Length)
                {
                    if (weaponSprites != null && index < weaponSprites.Length)
                    {
                        weaponSlotImages[i].sprite = weaponSprites[index];
                    }
                }

                break;
            }
        }

        if (!getWeapon.Contains(index))
        {
            getWeapon.Add(index);
        }
    }

    //切换武器
    public void Set_Weapon(int index)
    {
        if (index < 2)
        {
            GameObject.FindGameObjectWithTag("Player").gameObject.name = "Player1";
        }
        else
        {
            GameObject.FindGameObjectWithTag("Player").gameObject.name = "Player2";
        }

        if (wuqi_setbtn[index].name == Now_weaponbtn.name)
        {
            return;
        }

        // 切换武器模型
        for (int i = 0; i < Weapon_obj.Length; i++)
        {
            Weapon_obj[i].SetActive(i == index);
        }

        // 交换按钮位置（保持原逻辑）
        GameObject wuqi_now = Now_weaponbtn.transform.parent.gameObject;
        GameObject wuqi_select = wuqi_setbtn[index].transform.parent.gameObject;

        Now_weaponbtn.transform.SetParent(wuqi_select.transform);
        Now_weaponbtn.transform.localPosition = new Vector3(0, 0, 0);

        wuqi_setbtn[index].transform.SetParent(wuqi_now.transform);
        wuqi_setbtn[index].transform.localPosition = new Vector3(0, 0, 0);

        Now_weaponbtn = wuqi_setbtn[index];

        // 高亮当前选中的武器栏
        HighlightCurrentWeapon(index);
    }

    // 新增：高亮当前选中的武器
    void HighlightCurrentWeapon(int weaponIndex)
    {
        if (weaponSlotImages == null) return;

        // 查找这个武器所在的武器栏
        for (int i = 0; i < wuqilan.Length; i++)
        {
            if (wuqilan[i].transform.childCount > 0)
            {
                // 获取武器栏中的按钮
                Transform btn = wuqilan[i].transform.GetChild(0);
                if (btn != null)
                {
                    // 如果按钮的名称或索引匹配当前武器
                    if (btn.name == weaponIndex.ToString() ||
                        (weaponSprites != null && weaponSlotImages[i].sprite == weaponSprites[weaponIndex]))
                    {
                        // 高亮这个武器栏
                        weaponSlotImages[i].color = Color.yellow;

                        // 添加边框效果
                        Outline outline = weaponSlotImages[i].GetComponent<Outline>();
                        if (outline == null)
                        {
                            outline = weaponSlotImages[i].gameObject.AddComponent<Outline>();
                        }
                        outline.effectColor = Color.yellow;
                        outline.effectDistance = new Vector2(2, 2);
                    }
                    else
                    {
                        // 恢复正常
                        weaponSlotImages[i].color = Color.white;

                        // 移除边框
                        Outline outline = weaponSlotImages[i].GetComponent<Outline>();
                        if (outline != null)
                        {
                            Destroy(outline);
                        }
                    }
                }
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Add_coin(200);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            if (bagpanel.activeInHierarchy)
            {
                //如果背包已打开，则关闭
                bagpanel.SetActive(false);
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    ControlManager control = player.GetComponent<ControlManager>();
                    if (control != null)
                    {
                        control.enabled = true;
                    }
                }
                return;
            }

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                ControlManager control = playerObj.GetComponent<ControlManager>();
                if (control != null)
                {
                    control.enabled = false;
                }
            }
            bagpanel.SetActive(true);
        }
    }
}