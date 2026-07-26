using UnityEngine;
public class IndicatorBob : MonoBehaviour
{
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;
    private Vector3 _startPos;

    void Start() => _startPos = transform.localPosition;

    void Update()
    {
        transform.localPosition = _startPos + Vector3.up * Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobHeight;
    }
}