using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Threading;
using DG.Tweening;
using System.Linq;
using TMPro;
using UnityEngine.UI;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    private FoodPool _foodPool;
    private PopPreview _popPreview;
    private PutHandler _putHandler;
    private bool _input = false;
    private bool _isEnd = false;
    private bool _isStandby = false;

    private CancellationTokenSource _token = new CancellationTokenSource();
    List<FoodObj> _spawnedFoods = new List<FoodObj>();
    [SerializeField] private GameObject _topObj;
    [SerializeField] private GameObject _bottomObj;
    [SerializeField] private TextMeshProUGUI _manualText;
    [SerializeField] private RectTransform _manualRoot;
    void Start()
    {
        _foodPool = FoodPool.Instance;
        _popPreview = PopPreview.Instance;
        _putHandler = PutHandler.Instance;

        InputManager.Instance.KeyE.Subscribe(x =>
        {
            if (x == 1)
            {
                if (_isEnd) return;
                _input = true;
            }
        }).AddTo(this);

        InputManager.Instance.KeyR.Subscribe(x =>
        {
            if (x == 1)
            {
                if (!_isStandby) return;
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }).AddTo(this);

        GameFlow().Forget();
    }

    private async UniTask GameFlow()
    {
        Queue<FoodType> foodQueue = new Queue<FoodType>();
        List<FoodType> foodTypes = new List<FoodType>()
        {
            FoodType.Meat,
            FoodType.Lettuce,
            FoodType.Cheese,
            FoodType.Tomato,
        };

        var nextType = RandomTypeBase.GetRandomType(foodQueue, foodTypes, 2);
        var currentType = RandomTypeBase.GetRandomType(foodQueue, foodTypes, 2);

        if (foodQueue.Count < 2) foodQueue.Clear();

        _token = new CancellationTokenSource();
        while (!_isEnd)
        {
            try
            {
                var obj = _foodPool.GetFoodObj(currentType, _putHandler.transform.position);
                obj.transform.parent = _putHandler.transform;
                _popPreview.ShowPreview(nextType);

                _input = false;
                await UniTask.WaitUntil(() => _input, cancellationToken: _token.Token);

                obj.transform.parent = _foodPool.transform;
                obj.tag = "Food";
                obj.SetKinematic(false);
                _spawnedFoods.Add(obj);

                currentType = nextType;
                nextType = RandomTypeBase.GetRandomType(foodQueue, foodTypes, 2);

                if (_isEnd) break;
                await UniTask.WaitForSeconds(1f);
            }
            catch (System.OperationCanceledException)
            {
                Debug.Log("Game Ended");
            }
        }
        await UniTask.WaitForSeconds(1f);
        var foodObjs = _spawnedFoods.Where(f => f != null).Where(f => f.transform.position.y >= _bottomObj.transform.position.y).ToList();
        var maxY = foodObjs.Count() > 0 ? foodObjs.Max(f => f.transform.position.y) : _bottomObj.transform.position.y;
        await _topObj.transform.DOMoveY(maxY, 2f).SetEase(Ease.InOutSine).ToUniTask();
        await CameraController.Instance.GameEnd();
        await ResultManager.Instance.ShowResult(foodObjs.Select(f => f.FoodType).ToList());
        _manualText.text = "リトライ : R";
        await UniTask.Yield();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_manualText.GetComponent<RectTransform>());
        LayoutRebuilder.ForceRebuildLayoutImmediate(_manualRoot);
        _isStandby = true;
    }

    public void GameEnd()
    {
        if (_isEnd) return;
        _isEnd = true;
        _token?.Cancel();
        _putHandler.SetGameEnd(true);
        _putHandler.gameObject.SetActive(false);
    }
}
