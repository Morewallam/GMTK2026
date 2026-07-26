using UnityEngine;

public class FuelBucket: Item
{
    private float processPercent = 0.0f;

    [SerializeField] private Transform _fillLine;
    
    [Header("Fill Range")]
    [SerializeField] private Transform _emptyPosition;
    [SerializeField] private Transform _fullPosition;


    public void UpdatePercent(float percent)
    {
        if (percent < 0.0f)
        {
            percent = 0.0f;
            type = ItemType.EmptyFuelBucket;
        };

        if (percent >= 1.0f)
        {
            percent = 1.0f;
            type = ItemType.FullFuelBucket;
        }

        processPercent = percent;

        UpdateFillVisual();
        
    }
    
    private void UpdateFillVisual()
    {
        if (_fillLine == null || _emptyPosition == null || _fullPosition == null) return;

        _fillLine.position = Vector3.Lerp(_emptyPosition.position, _fullPosition.position, processPercent);
        _fillLine.localScale = Vector3.Lerp(_emptyPosition.localScale, _fullPosition.localScale, processPercent);
    }



}
