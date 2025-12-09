using UnityEngine;
using UnityEngine.UI;

class ClickIslandWidget : WidgetBase
{
	private Button _btn_IslandDestroyButton;
	private Button _btn_IslandInfoButton;
	private Button _btn_IslandUpLevelButton;
	private Button _btn_BuildButton;
	protected override void Awake()
	{
		base.Awake(); // 调用基类的Awake方法
		_btn_IslandDestroyButton = GameObject.Find("BackGround/m_btn_IslandDestroyButton").GetComponent<Button>();
		_btn_IslandInfoButton = GameObject.Find("BackGround/m_btn_IslandInfoButton").GetComponent<Button>();
		_btn_IslandUpLevelButton = GameObject.Find("BackGround/m_btn_IslandUpLevelButton").GetComponent<Button>();
		_btn_BuildButton = GameObject.Find("BackGround/m_btn_BuildButton").GetComponent<Button>();
	}

	private void OnClick_IslandDestroyButtonBtn()
	{
		//EventManager.Instance.TriggerEvent("IslandDestroy", _itemSelfID);
	}
	private void OnClick_IslandInfoButtonBtn()
	{

	}
	private void OnClick_IslandUpLevelButtonBtn()
	{

	}
	private void OnClick_BuildButtonBtn()
	{

	}

	/// <summary>
	/// 注册事件监听
	/// </summary>
	public override void RegisterEvents()
	{
		_btn_IslandDestroyButton.onClick.AddListener(OnClick_IslandDestroyButtonBtn);
		_btn_IslandInfoButton.onClick.AddListener(OnClick_IslandInfoButtonBtn);
		_btn_IslandUpLevelButton.onClick.AddListener(OnClick_IslandUpLevelButtonBtn);
		_btn_BuildButton.onClick.AddListener(OnClick_BuildButtonBtn);
	}

	/// <summary>
	/// 移除事件监听
	/// </summary>
	public override void UnregisterEvents()
	{
		_btn_IslandDestroyButton.onClick.RemoveListener(OnClick_IslandDestroyButtonBtn);
		_btn_IslandInfoButton.onClick.RemoveListener(OnClick_IslandInfoButtonBtn);
		_btn_IslandUpLevelButton.onClick.RemoveListener(OnClick_IslandUpLevelButtonBtn);
		_btn_BuildButton.onClick.RemoveListener(OnClick_BuildButtonBtn);
	}
}
