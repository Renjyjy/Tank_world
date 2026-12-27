using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardRowUI : MonoBehaviour
{
    [SerializeField] private Text rankText;
    [SerializeField] private Text nameText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timeText;

    public void SetData(int rank, string playerName, int score, string timeStr, Color color)
    {
        if (rankText != null)
        {
            rankText.text = $"第{rank}名";
            rankText.color = color;
        }

        if (nameText != null)
        {
            nameText.text = playerName;
            nameText.color = color;
        }

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
            scoreText.color = color;
        }

        if (timeText != null)
        {
            timeText.text = timeStr;
            timeText.color = color;
        }
    }

    public void SetEmpty(int rank)
    {
        SetData(rank, "虚位以待", 0, "0", Color.black);
    }
}
