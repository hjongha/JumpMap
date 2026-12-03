using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsGameEnd;
    public Vector3 currentSavePoint;

    [SerializeField] private GameObject[] CharacterPrefabs;
    [HideInInspector] public Transform PlayerTransform;
    [SerializeField] private TextMeshProUGUI timeTxt;
    [SerializeField] private TextMeshProUGUI bestScoreTxt;

    private float elaspedTime = 0f;
    private float bestScore = 0f;

    void Start()
    {
        Instance = this;
        IsGameEnd = false;

        GameObject Player = Instantiate(CharacterPrefabs[PlayerPrefs.GetInt("SelectedCharacter", 0)], currentSavePoint, Quaternion.identity);
        PlayerTransform = Player.transform;

        timeTxt.text = $"{elaspedTime:0.00}";
        bestScore = PlayerPrefs.GetFloat("BestScore", 99.99f);
        bestScoreTxt.text = $"BEST : {bestScore:0.00}";
    }

    void Update()
    {
        if (IsGameEnd) return;
        elaspedTime += Time.deltaTime;
        timeTxt.text = $"{elaspedTime:0.00}";
    }

    public void EndGame(bool isWin)
    {
        IsGameEnd = true;
        StartCoroutine(StopGameGradually());

        if (isWin)
        {
            if (elaspedTime < bestScore) PlayerPrefs.SetFloat("BestScore", elaspedTime);
        }
    }

    IEnumerator StopGameGradually()
    {
        float time = 0f;
        while (time < .5f)
        {
            time += Time.deltaTime;
            Time.timeScale = Mathf.Lerp(1f, 0f, time * 2f);
            yield return null;
        }
    }
}