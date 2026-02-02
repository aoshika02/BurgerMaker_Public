using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class ResultManager : SingletonMonoBehaviour<ResultManager>
{
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private RectTransform _resultPanel;
    private static readonly FoodType[] PriorityOrder =
{
    FoodType.Cheese,
    FoodType.Meat,
    FoodType.Tomato,
    FoodType.Lettuce,
};
    private void Start()
    {
        _resultText.text = "";
        _resultPanel.localScale = new Vector3(1f, 0f, 1f);
    }
    public async UniTask ShowResult(List<FoodType> foodTypes)
    {
        SetResult(foodTypes);
        await _resultPanel.DOScaleY(1f, 0.5f).SetEase(Ease.OutBack);
    }

    public void SetResult(List<FoodType> foodTypes)
    {
        if (foodTypes == null || foodTypes.Count == 0)
        {
            _resultText.text = "バンズ";
            return;
        }

        var grouped = foodTypes
            .GroupBy(x => x)
            .Select(g => new FoodData
            {
                FoodType = g.Key,
                Count = g.Count()
            })
            .ToList();

        int maxCount = grouped.Max(x => x.Count);

        var topFoods = grouped
            .Where(x => x.Count == maxCount)
            .ToList();

        foreach (var type in PriorityOrder)
        {
            var food = topFoods.FirstOrDefault(x => x.FoodType == type);
            if (food != null)
            {
                SetResultText(food.Count, food.FoodType);
                return;
            }
        }

        _resultText.text = "バンズ";
    }


    private void SetResultText(int count, FoodType foodType) 
    {
        if(count== 1 && foodType == FoodType.Meat)
        {
            _resultText.text = "ハンバーガー";
            return;
        }
        _resultText.text = $"{CountToText(count)}{FoodTypeToText(foodType)}バーガー";
    }

    private string FoodTypeToText(FoodType foodType)
    {
        switch (foodType)
        {
            case FoodType.Meat:
                return "";
            case FoodType.Lettuce:
                return "レタス";
            case FoodType.Cheese:
                return "チーズ";
            case FoodType.Tomato:
                return "トマト";
            default:
                return "";
        }
    }

    private string CountToText(int count)
    {
        switch (count)
        {
            case 1:
                return "";
            case 2:
                return "ダブル";
            case 3:
                return "トリプル";
            case 4:
                return "クアドラプル";
            case 5:
                return "クインティプル";
            case 6:
                return "セクスタプル";
            case 7:
                return "セプタプル";
            case 8:
                return "オクタプル";
            case 9:
                return "ノナプル";
            case 10:
                return "ディカプル";
            default:
                return null;
        }
    }
}

public class FoodData 
{
    public FoodType FoodType;
    public int Count;
}