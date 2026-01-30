using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ButtonHandler : MonoBehaviour
{
    public GameObject gameManagerObject; // ゲームマネージャーのオブジェクト
    public GameManager gameManager; // ゲームマネージャースクリプトの参照

    public GameObject endButton; // 終了ボタンのオブジェクト
    public GameObject continueButton; // 続けるボタンのオブジェクト
    public GameObject titleButton; // タイトルボタンのオブジェクト
    public GameObject howToPlayButton; // HowToPlayボタンのオブジェクト
    public GameObject mainButton; // ゲーム開始ボタンのオブジェクト
    public GameObject nextButton; // 次へボタンのオブジェクト
    public GameObject RestartPressed; // やり直すボタンのオブジェクト

    // ゲームが始まった時に最初に実行される
    void Start()
    {
        // GameManager スクリプトの参照を取得
        gameManager = gameManagerObject.GetComponent<GameManager>();

    }

    // 毎フレーム呼び出される
    void Update()
    {
       
    }

    // 終了ボタンが押されたときにスコアシーンに移行するメソッド
    public void OnEndButtonPressed()
    {
        SceneManager.LoadScene("Score"); // "Score" シーンに移行
        Debug.Log("終了ボタンが押されました。スコアシーンに移行します。");
    }

    // 続けるボタンが押されたときにメインシーンに移行するメソッド
    public void OnContinuePressed()
    {
        SceneManager.LoadScene("Main"); // "Main" シーンに移行
        Debug.Log("続けるボタンが押されました。メインシーンに移行します。");
    }

    // タイトルボタンが押されたときにタイトル画面に移行
    public void OnTitlePressed()
    {
        SceneManager.LoadScene("Title"); // "Title" シーンに移行
        Debug.Log("タイトルボタンが押されました。タイトルシーンに移行します。");
    }

    // スタートボタンが押されたときにゲームプレイ画面に移行
    public void OnGameStartPressed()
    {
        SceneManager.LoadScene("Main"); // "Main" シーンに移行
        Debug.Log("ゲームスタートボタンが押されました。ゲームのメインシーンに移行します。");
    }

    // HowToPlayボタンが押されたときにHowToPlay画面に移行
    public void OnHowToPlayPressed()
    {
        SceneManager.LoadScene("HowToPlay"); // "HowToPlay" シーンに移行
        Debug.Log("HowToPlayボタンが押されました。HowToPlayシーンに移行します。");
    }

    // 次へボタンが押されたときに、画面の内容をリセットして新しいゲームを開始する
    public void OnNextPressed()
    {
        //続ける、やり直すボタンを消す。
        gameManager.nextButton.SetActive (false);
        gameManager.RestartPressed.SetActive (false);
        SceneManager.LoadScene("Main"); // "Main" シーンに移行
        Debug.Log("次へボタンが押されました。ゲームがリセットされます。");
    }

    // やり直しボタンが押されたときの処理
    public void OnRestartPressed()
    {
        ContinueJudge(); // ゲームの状態をリセットして再開する
        Debug.Log("やり直しボタンが押されました。ゲームが再開されます。");
    }

    // ゲームをリセットして再開するメソッド
    public void ContinueJudge()
    {
        Debug.Log("やりなおしボタンがタップされた際の初期化を開始");
        // 現在の合計得点をリセット
        gameManager.NowTarget = 0;
        
        // ゲーム終了フラグをリセット
        gameManager.gameEnded = false; 
        
        // タップされた玉のタグをリセット
        gameManager.tappedTamas.Clear();

        // 既存のTamaオブジェクトを全て削除
        for (int i = 1; i <= 10; i++)
        {
            GameObject[] existingTamaObjects = GameObject.FindGameObjectsWithTag("Tama" + i);
            foreach (GameObject tama in existingTamaObjects)
            {
                if (tama != null)
                {
                    Destroy(tama); // 各Tamaオブジェクトを削除
                }
            }
        }

        // Tamaオブジェクトを初期位置に再配置
        for (int i = 0; i < gameManager.initialPositions.Length; i++)
        {
            if (gameManager.TamaPrefabs[i] != null)
            {
                GameObject tama = Instantiate(gameManager.TamaPrefabs[i], gameManager.initialPositions[i], Quaternion.identity);
                tama.tag = "Tama" + (i + 1); // タグを設定
            }
        }

        // 現在の合計点のUIを更新
        gameManager.NowTargetUI.text = gameManager.NowTarget.ToString();

        // ありがとうメッセージを非表示
        gameManager.ThankYouMessage.SetActive(false);

        // 諦めのメッセージ非表示
        gameManager.RejectMessage.SetActive(false); 

        // 要求メッセージを表示
        gameManager.RequestMessage.SetActive(true);

        //続ける、やり直すボタンを消す。
        gameManager.nextButton.SetActive (false);
        gameManager.RestartPressed.SetActive (false);

        //元居た動物を消し去る
        gameManager.RemoveCurrentAnimalPrefab();

        // 動物オブジェクトを再配置
        gameManager.DisplayRandomAnimalPrefab();

        Debug.Log("再度同じ目標でゲームを再開します。");

        Debug.Log("やりなおしボタンがタップされた際の初期化が完了しました。");
    }
}
