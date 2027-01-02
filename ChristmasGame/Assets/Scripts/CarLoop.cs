using UnityEngine;
using System.Collections.Generic;

public class CarLoop : MonoBehaviour
{
    [SerializeField] private Transform _startPoint;
    [SerializeField] private Transform _endPoint;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private GameObject _carPrefab;
    [SerializeField] private float _spawnInterval = 3f;
    private readonly List<Rigidbody> _activeCars = new List<Rigidbody>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_startPoint == null || _endPoint == null || _carPrefab == null)
            return;

        if (_spawnInterval > 0f)
            InvokeRepeating(nameof(SpawnCar), 0f, _spawnInterval);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (_endPoint == null)
            return;

        for (int i = _activeCars.Count - 1; i >= 0; i--)
        {
            Rigidbody car = _activeCars[i];

            if (car == null)
            {
                _activeCars.RemoveAt(i);
                continue;
            }

            Vector3 nextPosition = Vector3.MoveTowards(
                car.position,
                _endPoint.position,
                _speed * Time.fixedDeltaTime
            );
            car.MovePosition(nextPosition);

            if (Vector3.Distance(nextPosition, _endPoint.position) <= 0.001f)
            {
                _activeCars.RemoveAt(i);
                Destroy(car.gameObject);
            }
        }
    }

    void SpawnCar()
    {
        if (_startPoint == null || _endPoint == null || _carPrefab == null)
            return;

        GameObject carObject = Instantiate(_carPrefab, _startPoint.position, _startPoint.rotation);
        Rigidbody carRigidbody = carObject.GetComponent<Rigidbody>();
        if (carRigidbody == null)
            carRigidbody = carObject.AddComponent<Rigidbody>();

        carRigidbody.isKinematic = true;
        carRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        carRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        _activeCars.Add(carRigidbody);
    }

    void OnDisable()
    {
        CancelInvoke();
    }
}
