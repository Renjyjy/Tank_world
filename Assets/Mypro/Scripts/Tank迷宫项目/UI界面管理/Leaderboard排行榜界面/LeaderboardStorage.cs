using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]                   //序列化
public class LeaderboardEntry        //排行榜记录
{
    public string playerName;
    public int score;
    public int clearTime;       //通关时间
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}


public static class LeaderboardStorage            //排行榜存储
{
    private const string LeaderboardKey = "LeaderboardData";
    public const int MaxLeaderboardCount = 10;

    public static LeaderboardData Load()        //读取
    {
        string json = PlayerPrefs.GetString(LeaderboardKey, "");             //PlayerPrefs是Unity本地存档工具  是字典[键 —> 值]
        if (string.IsNullOrEmpty(json))
            return new LeaderboardData();

        try
        {
            LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(json);       
            return data ?? new LeaderboardData();
            //等价于    data != null ? data : new LeaderboardData();
        }
        catch                   //如果 json 格式损坏（比如被手动改坏、存储异常），FromJson 会抛异常。跳转到 catch 返回新的空排行榜
        {
            return new LeaderboardData();
        }
    }

    public static void Save(LeaderboardData data)
    {
        string json = JsonUtility.ToJson(data);           // 1. 排行榜对象 → JSON 字符串

        PlayerPrefs.SetString(LeaderboardKey, json);      // 2. 先写进 PlayerPrefs 的内存缓存

        PlayerPrefs.Save();                               // 3. 通知 Unity 立即写入磁盘
    }

    /// <summary>通关后写入一条真实记录</summary>
    public static void Add(string playerName, int score, int clearTime)
    {
        LeaderboardData data = Load();

        data.entries.Add(new LeaderboardEntry
        {
            playerName = playerName,
            score = score,
            clearTime = clearTime
        });

        //按通关时间升序排列
        //data.entries.Sort((a, b) => a.clearTime.CompareTo(b.clearTime));
        //因为(a,b)，外边a.clearTime.CompareTo(b.clearTime)   a 在前 b 在后 升序
        //           外边                                     b 在前 a 在后 降序

        //int.CompareTo(int) 返回值规则：
        //情况                          返回值      Sort 的理解
        //a.clearTime<b.clearTime        负数        a 排在 b 前面
        //a.clearTime == b.clearTime      0          顺序无所谓
        //a.clearTime > b.clearTime      正数        a 排在 b 后面
        data.entries.Sort((a, b) =>
        {
            // 先比通关时间（升序）
            int byTime = a.clearTime.CompareTo(b.clearTime);
            if (byTime != 0) return byTime;

            // 时间相同，再比分数（降序）
            return b.score.CompareTo(a.score);
        });

        if (data.entries.Count > MaxLeaderboardCount)
            data.entries.RemoveRange(MaxLeaderboardCount, data.entries.Count - MaxLeaderboardCount);
        //    ↑          ↑               ↑                    ↑
        //  记录列表   批量删除方法    开始删除的索引      要删除的数量

        Save(data);
    }

    public static List<LeaderboardEntry> GetEntries()
    {
        return Load().entries;
    }

    /// <summary>把秒数格式化成 "17秒" 或 "1分36秒"</summary>
    public static string FormatTime(int totalSeconds)
    {
        if (totalSeconds < 60)
            return $"{totalSeconds}秒";

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return $"{minutes}分{seconds}秒";
    }

}
