using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TaskUIEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Image fillBar;

    private float _duration;
    private float _elapsed;

    public void Setup(string taskName, float duration)
    {
        label.text = taskName;
        _duration = duration;
        _elapsed = 0f;
        fillBar.fillAmount = 1f;
    }

    void Update()
    {
        _elapsed += Time.deltaTime;
        fillBar.fillAmount = Mathf.Clamp01(1f - (_elapsed / _duration));
    }
}