using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleSceneLoader : MonoBehaviour
{

    [Header("넘어갈 씬 이름")]
    private string mainSceneName = "PlayScene";

    [Header("시작 버튼")]
    [SerializeField]private Button startButton;

    private void OnEnable()
    {
        if(startButton != null) startButton.onClick.AddListener(LoadMainScene);
    }
    private void OnDisable()
    {
        if(startButton != null) startButton?.onClick.RemoveListener(LoadMainScene);
    }


    public void LoadMainScene()
    {
        if (string.IsNullOrEmpty(mainSceneName))
        {
            Debug.LogError("플레이 씬 이름이 설정되지 않았습니다.");
            return;
        }
        SceneManager.LoadScene(mainSceneName);
        Debug.Log($"씬 전환: {mainSceneName} ");
    }
}
