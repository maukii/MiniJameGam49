using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] CanvasGroup gameOverUI;
    [SerializeField] TextMeshProUGUI scroreLabel;

    int score = 0;


    void OnEnable()
    {
        EndOfLine.OnLineEndReached += GameOver;
        Mine.OnMineTriggered += GameOver;
        DropZone.OnItemDropped += IncreaseScore;
    }

    void OnDisable()
    {
        EndOfLine.OnLineEndReached -= GameOver;
        Mine.OnMineTriggered -= GameOver;
        DropZone.OnItemDropped -= IncreaseScore;
    }

    void IncreaseScore()
    {
        score++;
        scroreLabel.text = $"{score}";
    }

    void GameOver()
    {
        StartCoroutine(FadeInCanvasGroup());
    }

    IEnumerator FadeInCanvasGroup()
    {
        gameOverUI.interactable = false;
        gameOverUI.blocksRaycasts = false;

        float start = gameOverUI.alpha;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 2f;
            gameOverUI.alpha = Mathf.Lerp(start, 1f, t);
            yield return null;
        }

        gameOverUI.alpha = 1f;
        gameOverUI.interactable = true;
        gameOverUI.blocksRaycasts = true;
    }

    public void PlayAgain()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
