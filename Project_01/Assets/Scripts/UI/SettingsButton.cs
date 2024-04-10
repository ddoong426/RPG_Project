using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    public Button ConfirmBtn;
    public Button BackBtn;
    public Button ReturnToLobbyBtn;

    [SerializeField] private GamePlayUIManager gamePlayUIManager;

    public void Awake()
    {
        BackBtn.onClick.AddListener(() => gamePlayUIManager.CloseUIMenu());
        ReturnToLobbyBtn.onClick.AddListener(() => gamePlayUIManager.ReturnToTitleScene());
        ConfirmBtn.onClick.AddListener(() => SaveManager.Instance.SaveGame());
    }


}
