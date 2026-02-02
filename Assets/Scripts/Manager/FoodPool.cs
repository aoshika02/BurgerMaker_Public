using System;
using System.Collections.Generic;
using UnityEngine;

public class FoodPool : SingletonMonoBehaviour<FoodPool>
{
    private GenericFoodPool<FoodObj> _foodPool;
    [SerializeField] private List<FoodPoolInfo> _foodPoolInfos;

    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        _foodPool = new GenericFoodPool<FoodObj>(null, transform, _foodPoolInfos);
    }

    public FoodObj GetFoodObj(FoodType foodType, Vector3 pos)
    {
        return _foodPool.Get(foodType, pos);
    }

    public void ReleaseFoodObj(FoodType foodType, FoodObj instance)
    {
        _foodPool.Release(foodType, instance);
    }
}

[Serializable]
public class FoodPoolInfo
{
    public FoodType FoodType;
    public GameObject Prefab;
}

public class GenericFoodPool<T> : GenericObjectPool<T> where T : FoodObj
{
    private Dictionary<FoodType, GenericObjectPool<T>> _foodPools = new Dictionary<FoodType, GenericObjectPool<T>>();
    public GenericFoodPool(GameObject instance, Transform parent, List<FoodPoolInfo> infos) : base(instance, parent)
    {
        if (infos != null)
        {
            foreach (var info in infos)
            {
                _foodPools.TryAdd(info.FoodType, new GenericObjectPool<T>(info.Prefab, parent));
            }
        }
    }

    public T Get(FoodType foodType,Vector3 pos)
    {
        if (_foodPools.TryGetValue(foodType, out var pool))
        {
            var obj = pool.Get();
            obj.transform.position = pos;
            obj.FoodType = foodType;
            obj.SetKinematic(true);
            return obj;
        }
        Debug.LogError($"No pool found for FoodType: {foodType}");
        return null;
    }

    public void Release(FoodType foodType, T instance)
    {
        if (_foodPools.TryGetValue(foodType, out var pool))
        {
            pool.Release(instance);
            return;
        }
        Debug.LogError($"No pool found for FoodType: {foodType}");
    }

}
