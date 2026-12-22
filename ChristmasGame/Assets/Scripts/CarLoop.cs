using UnityEngine;
using System.Collections.Generic;

public class CarLoop : MonoBehaviour
{
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Transform _endPoint;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private GameObject _carPrefab;
    [SerializeField] private float _spawnInterval = 3f;
    private readonly List<GameObject> _activeCars = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_startPoint == null || _endPoint == null || _carPrefab == null)
            return;

        if (_spawnInterval > 0f)
            InvokeRepeating(nameof(SpawnCar), 0f, _spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        if (_endPoint == null)
            return;

        for (int i = _activeCars.Count - 1; i >= 0; i--)
        {
            GameObject car = _activeCars[i];

            if (car == null)
            {
                _activeCars.RemoveAt(i);
                continue;
            }

            car.transform.position = Vector3.MoveTowards(
                car.transform.position,
                _endPoint.position,
                _speed * Time.deltaTime
            );

            if (Vector3.Distance(car.transform.position, _endPoint.position) <= 0.001f)
            {
                _activeCars.RemoveAt(i);
                Destroy(car);
            }
        }
    }

    void SpawnCar()
    {
        if (_startPoint == null || _endPoint == null || _carPrefab == null)
            return;

        GameObject car = Instantiate(_carPrefab, _startPoint.position, _startPoint.rotation);
        _activeCars.Add(car);
    }

    void OnDisable()
    {
        CancelInvoke();
    }
}
