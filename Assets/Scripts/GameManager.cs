using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int Target = 0; // ゴールの数字の変数
    public int NowTarget = 0; // 足された合計の数字の変数
    public static int CorrectScore = 0; //正解数の変数
    public static int InCorrectScore = 0; //不正解数の変数
    public TextMeshProUGUI TargetUI; // ゴールの数値を画面に表示するための変数
    public TextMeshProUGUI NowTargetUI; // 足された合計の数字を画面に表示するための変数
    public GameObject[] animalPrefabs; // プレファブを格納する配列
    public GameObject[] TamaPrefabs; // 玉のプレファブを格納する配列（変更）
    public GameObject RequestMessage; // エサを要求する厚かましいメッセージオブジェクト
    public GameObject ThankYouMessage; // ありがとうメッセージのオブジェクト
    public GameObject RejectMessage; //食べることを諦めてしまった動物の嘆きオブジェクト
    public GameObject currentAnimalPrefabInstance; // GameManager クラス内のフィールドとして、インスタンスを保持するための変数
    public Vector3[] initialPositions; // 玉の初期位置を記憶するための配列
    public GameObject nextButton; // 次へボタンのオブジェクト
    public GameObject RestartPressed; // やり直すボタンのオブジェクト
    public HashSet<string> tappedTamas = new HashSet<string>(); // タップされた玉のタグを保持するハッシュセット HashSet = 一度登録したものは登録できないようにする。
    public bool gameEnded = false; // ゲームが終了したかどうかを保持するフラグ

    void Start()
    {
        
        Target = GenerateRandomNumber(3, 55); // 3から55の間のランダムな数字を生成
        Debug.Log("生成された目標の数字は: " + Target); // 生成されたランダムな数字をコンソールに表示
        // 要求メッセージを表示
        RequestMessage.SetActive(true);

        TargetUI.text = Target.ToString(); // 足し算の目標値を画面上に表示
        DisplayRandomAnimalPrefab(); // 指定された位置にプレファブをランダムに表示

        // 玉の初期位置を記憶
        initialPositions = new Vector3[TamaPrefabs.Length];
        for (int i = 0; i < TamaPrefabs.Length; i++)
        {
            initialPositions[i] = TamaPrefabs[i].transform.position;
        }
    }

    void Update()
    {
        if (gameEnded)
        {
            return; // ゲーム終了時にはタッチを無視
        }

        // スマートフォンのタッチを検出
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Vector2 touchPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            RaycastHit2D hit = Physics2D.Raycast(touchPosition, Vector2.zero);

            if (hit.collider != null)
            {
                // ヒットしたオブジェクトのタグをチェックして得点を計算
                string tag = hit.collider.gameObject.tag;
                if (tag.StartsWith("Tama") && !tappedTamas.Contains(tag)) // まだタップされていない場合のみ処理
                {
                    tappedTamas.Add(tag); // タップされたタグをハッシュセットに追加してタップした数字をタップできないようにする。

                    // タグから数字部分を取り出す
                    string numberPart = tag.Substring(4); // 4番目のインデックス以降の文字を取得
                    int score;
                    if (int.TryParse(numberPart, out score))
                    {
                        // アニメーションを再生
                        Animator animator = hit.collider.gameObject.GetComponent<Animator>();
                        if (animator != null)
                        {
                            // タグに応じたアニメーションフラグを設定
                            animator.SetBool("Roll" + numberPart, true);
                        }

                        NowTarget += score; // 現在の得点に加算
                        NowTargetUI.text = NowTarget.ToString(); // UIに得点を表示
                        Debug.Log("得点: " + score); // コンソールに得点を表示
                        Destroy(hit.collider.gameObject, 2f); // タップされたプレファブを削除（アニメーション後に削除）
                        CheckGameState(); // ゲームの状態を確認
                    }
                    else
                    {
                        Debug.LogError("タグの数字部分を解析できませんでした: " + numberPart);
                    }
                }
            }
        }
    }

    // ゲームの状態を確認するメソッド
    void CheckGameState()
    {
        // 目標の数字に到達した場合
        if (NowTarget == Target)
        {
            gameEnded = true; // ゲーム終了フラグを設定
            CorrectScore++;//正解数を加算
            Debug.Log("現在の正解数は" + CorrectScore);
            RequestMessage.SetActive(false); // 要求メッセージを非表示
            ThankYouMessage.SetActive(true); // ありがとうメッセージを表示
            Debug.Log("おめでとうございます！目標に達しました！");
            Invoke("ResetGame", 3f); // あめでとう画面表示から5秒後にゲームの初期化
        }
        
        // 現在の合計が目標を超えた場合
        else if (NowTarget > Target)
        {
            gameEnded = true; // ゲーム終了フラグを設定
            InCorrectScore++; //不正解数を加算
            Debug.Log("現在の不正解数は" + InCorrectScore);
            
            RequestMessage.SetActive(false); // 要求メッセージを非表示
            RejectMessage.SetActive(true); // 諦めのメッセージ表示
            
            nextButton.SetActive (true);
            RestartPressed.SetActive (true);
        }
        else
        {
            // 目標を達成していないときは要求メッセージを表示
            RequestMessage.SetActive(true);
        }
    }

    // 指定された範囲のランダムな数字を生成するメソッド
    int GenerateRandomNumber(int min, int max)
    {
        return Random.Range(min, max + 1);
    }

    // 指定された位置にランダムな動物プレファブを表示するメソッド
    public void DisplayRandomAnimalPrefab()
    {
        GameObject randomPrefab = animalPrefabs[Random.Range(0, animalPrefabs.Length)];
        Vector3 position = new Vector3(3.49f, 2.49f, 0); // 表示する位置を指定
        currentAnimalPrefabInstance = Instantiate(randomPrefab, position, Quaternion.identity); // プレファブを生成し、インスタンスを保持
    }

    // 表示された動物プレファブを削除するメソッド
    public void RemoveCurrentAnimalPrefab()
    {
        if (currentAnimalPrefabInstance != null)
        {
            Destroy(currentAnimalPrefabInstance);
            currentAnimalPrefabInstance = null;
            Debug.Log("現在の動物プレファブが削除されました。");
        }
    }

    // ゲームを初期化するメソッド
    public void ResetGame()
    {

        // 目標の数字を再生成
        Target = GenerateRandomNumber(3, 55);

        // 現在の合計得点をリセット
        NowTarget = 0;
        
        // タップされた玉のタグをリセット
        tappedTamas.Clear();

        // ゲーム終了フラグをリセット
        gameEnded = false;

        // 既存のTamaオブジェクトを全て削除
        for (int i = 1; i <= 10; i++)
        {
            GameObject[] existingTamaObjects = GameObject.FindGameObjectsWithTag("Tama" + i);
            foreach (GameObject tama in existingTamaObjects)
            {
                if (tama != null)
                {
                    // アニメーターを取得してRollフラグをリセット
                    Animator animator = tama.GetComponent<Animator>();
                    if (animator != null)
                    {
                        animator.SetBool("Roll" + i, false);
                    }
                    Destroy(tama); // 各Tamaオブジェクトを削除
                }
            }
        }

        // Tamaオブジェクトを初期位置に再配置
        for (int i = 0; i < initialPositions.Length; i++)
        {
            if (TamaPrefabs[i] != null)
            {
                GameObject tama = Instantiate(TamaPrefabs[i], initialPositions[i], Quaternion.identity);
                tama.tag = "Tama" + (i + 1); // タグを設定
            }
        }

        // UIの表示を更新
        TargetUI.text = Target.ToString();
        NowTargetUI.text = NowTarget.ToString();
        
        // ありがとうメッセージを非表示
        ThankYouMessage.SetActive(false);
        
        // 諦めのメッセージ非表示
        RejectMessage.SetActive(false); 

        // 要求メッセージを表示
        RequestMessage.SetActive(true);
        
        // 現在表示されている動物プレファブを削除
        if (currentAnimalPrefabInstance != null)
        {
            Destroy(currentAnimalPrefabInstance);
        }

        // 初期位置に動物プレファブを表示
        DisplayRandomAnimalPrefab();
        Debug.Log("ゲームが初期化されました。新しい目標は: " + Target);
    }

    //正解数を返すメソッド
    public static int getCorrectScore()
    {
        return CorrectScore;
    }

    //不正解数を返すメソッド
    public static int getInCorrectScore()
    {
        return InCorrectScore;
    }
}
