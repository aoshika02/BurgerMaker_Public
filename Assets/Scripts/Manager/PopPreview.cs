using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PopPreview : SingletonMonoBehaviour<PopPreview>
{
    [SerializeField] private List<FoodPoolInfo> _foodPoolInfos;
    private Dictionary<FoodType, GameObject> _previewPrefabs = new Dictionary<FoodType, GameObject>();
    private FoodType _currentFoodType = FoodType.None;

    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        foreach (var info in _foodPoolInfos)
        {
            _previewPrefabs.TryAdd(info.FoodType, info.Prefab);
            info.Prefab.SetActive(false);
            info.Prefab.transform
                .DORotate(new Vector3(360, 360, 0), 5, RotateMode.LocalAxisAdd)
                .SetLink(info.Prefab).SetLoops(-1)
                .SetEase(Ease.Linear);
        }
    }

    public void ShowPreview(FoodType foodType)
    {
        if(GetFoodObj(_currentFoodType, out var currentFoodObj))
        {
            currentFoodObj.SetActive(false);
        }
        if (GetFoodObj(foodType, out currentFoodObj))
        {
            _currentFoodType = foodType;
            currentFoodObj.SetActive(true);
        }
    }

    private bool GetFoodObj(FoodType foodType,out GameObject outFoodObj)
    {
        if (_previewPrefabs.TryGetValue(foodType, out var prefab))
        {
            outFoodObj = prefab;
            return true;
        }
        Debug.LogWarning($"No preview prefab found for FoodType: {foodType}");
        outFoodObj = null;
        return false;
    }
}
