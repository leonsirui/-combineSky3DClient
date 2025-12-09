using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestBuildingUI : MonoBehaviour
{
    // 五个按钮的引用
    [SerializeField] private Button button1;
    [SerializeField] private Button button2;
    [SerializeField] private Button button3;
    [SerializeField] private Button button4;
    [SerializeField] private Button button5;
    [SerializeField] private Button button6;
    [SerializeField] private Button button7;
    [SerializeField] private Button button8;
    [SerializeField] private Button button9;
    [SerializeField] private Button button10;


    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        // 为所有按钮绑定点击事件
        if (button1 != null)
            button1.onClick.AddListener(OnButton1Click);
        if (button2 != null)
            button2.onClick.AddListener(OnButton2Click);
        if (button3 != null)
            button3.onClick.AddListener(OnButton3Click);
        if (button4 != null)
            button4.onClick.AddListener(OnButton4Click);
        if (button5 != null)
            button5.onClick.AddListener(OnButton5Click);
        if (button6 != null)
            button6.onClick.AddListener(OnButton6Click);
        if (button7 != null)
            button7.onClick.AddListener(OnButton7Click);
        if (button8 != null)
            button8.onClick.AddListener(OnButton8Click);
        if (button9 != null)
            button9.onClick.AddListener(OnButton9Click);
        if (button10 != null)
            button10.onClick.AddListener(OnButton10Click);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// 显示UI
    /// </summary>
    public void Show()
    {
        EventManager.Instance.TriggerEvent("PlacementEnd");
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 隐藏UI
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // 按钮1的触发方法
    public void OnButton1Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Island, 1);
        Hide();
    }

    // 按钮2的触发方法
    public void OnButton2Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Island, 2);
        Hide();
    }

    // 按钮3的触发方法
    public void OnButton3Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Island, 3);
        Hide();
    }

    // 按钮4的触发方法
    public void OnButton4Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Island, 4);
        Hide();
    }

    // 按钮5的触发方法
    public void OnButton5Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Island, 5);
        Hide();
    }

    // 按钮6的触发方法
    public void OnButton6Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Bridge, 201);
        Hide();
    }

    // 按钮7的触发方法
    public void OnButton7Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Bridge, 202);
        Hide();
    }

    // 按钮8的触发方法
    public void OnButton8Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Bridge, 203);
        Hide();
    }

    // 按钮9的触发方法
    public void OnButton9Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Building, 101);
        Hide();
    }

    // 按钮10的触发方法
    public void OnButton10Click()
    {
        EventManager.Instance.TriggerEvent<PlacementType, int>("PlacementStart", PlacementType.Building, 102);
        Hide();
    }

    // OnDestroy is called when the MonoBehaviour will be destroyed
    private void OnDestroy()
    {
        // 移除所有按钮的点击事件监听器，避免内存泄漏
        if (button1 != null)
            button1.onClick.RemoveListener(OnButton1Click);
        if (button2 != null)
            button2.onClick.RemoveListener(OnButton2Click);
        if (button3 != null)
            button3.onClick.RemoveListener(OnButton3Click);
        if (button4 != null)
            button4.onClick.RemoveListener(OnButton4Click);
        if (button5 != null)
            button5.onClick.RemoveListener(OnButton5Click);
        if (button6 != null)
            button6.onClick.RemoveListener(OnButton6Click);
        if (button7 != null)
            button7.onClick.RemoveListener(OnButton7Click);
        if (button8 != null)
            button8.onClick.RemoveListener(OnButton8Click);
        if (button9 != null)
            button9.onClick.RemoveListener(OnButton9Click);
        if (button10 != null)
            button10.onClick.RemoveListener(OnButton10Click);
    }
}
