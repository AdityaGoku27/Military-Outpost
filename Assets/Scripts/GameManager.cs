using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int score;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance.UpdateScore(score);
    }
}
