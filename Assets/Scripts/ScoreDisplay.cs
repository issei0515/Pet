using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI correctScoreText; // 正解数を表示するためのUI
    public TextMeshProUGUI incorrectScoreText; // 不正解数を表示するためのUI

    private GameManager gameManager; // GameManagerクラスのインスタンスを保持する変数

    void Start()
    {
        // ゲームオブジェクトからGameManagerコンポーネントを取得
        gameManager = FindObjectOfType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("GameManagerが見つかりませんでした。");
        }
        else
        {
            Debug.Log("GameManagerが正常に見つかりました。");
        }
    }

    void Update()
    {

        if (gameManager != null)
        {
            // 正解数と不正解数の表示を更新
            correctScoreText.text = GameManager.getCorrectScore().ToString();
            incorrectScoreText.text = GameManager.getInCorrectScore().ToString();

        }
        else
        {
            Debug.LogError("GameManagerがnullです。");
        }
    }
}
