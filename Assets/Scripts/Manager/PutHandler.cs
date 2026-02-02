using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class PutHandler : SingletonMonoBehaviour<PutHandler>
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private Vector2 _origin;
    [SerializeField] private float _radius;
    [SerializeField] private float _moveSpeed;

    private int _moveDirectionX;
    private int _moveDirectionY;

    private CameraController _cameraController;
    private bool _isGameEnd = false;

    private void Start()
    {
        if (CheckInstance() == false) return;
        _cameraController = CameraController.Instance;
        transform.position = new Vector3(_origin.x, transform.position.y, _origin.y);

        InputManager.Instance.KeyW.Subscribe(x =>
        {
            if (x == 1)
            {
                _moveDirectionY++;
                return;
            }
            _moveDirectionY--;
        }).AddTo(this);

        InputManager.Instance.KeyS.Subscribe(x =>
        {
            if (x == 1)
            {
                _moveDirectionY--;
                return;
            }
            _moveDirectionY++;
        }).AddTo(this);

        InputManager.Instance.KeyA.Subscribe(x =>
        {
            if (x == 1)
            {

                _moveDirectionX--;
                return;
            }
            _moveDirectionX++;
        }).AddTo(this);

        InputManager.Instance.KeyD.Subscribe(x =>
        {
            if (x == 1)
            {
                _moveDirectionX++;
                return;
            }
            _moveDirectionX--;
        }).AddTo(this);
    }

    private void Update()
    {
        if (_isGameEnd) return;
        Vector3 input = new Vector3(_moveDirectionX, 0, _moveDirectionY).normalized;

        Vector3 move = _cameraController.transform.rotation * input * _moveSpeed * Time.deltaTime;

        move.y = 0;

        Vector3 newPosition = transform.position + move;

        if (Vector2.Distance(_origin, new Vector2(newPosition.x, newPosition.z)) <= _radius)
        {
            transform.position = newPosition;
            _lineRenderer.SetPosition(0, new Vector3(transform.position.x, 0, transform.position.z));
            _lineRenderer.SetPosition(1, transform.position);
        }
    }

    public void SetGameEnd(bool isEnd)
    {
        _isGameEnd = isEnd;
    }
}
