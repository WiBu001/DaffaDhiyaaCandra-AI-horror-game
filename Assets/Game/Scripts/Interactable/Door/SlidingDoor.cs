using System.Collections;
using UnityEngine;
 
public class SlidingDoor : Door
{
    [SerializeField]
    private Vector3 _openPosition; // Posisi pintu saat terbuka
    [SerializeField]
    private Vector3 _closedPosition; // Posisi pintu saat tertutup
 
    public override void Open()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine); // Menghentikan animasi yang sedang berjalan
        }
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_openPosition));
        base.Open();
    }
 
    public override void Close()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine); // Menghentikan animasi yang sedang berjalan
        }
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_closedPosition));
        base.Close();
    }
 
    private IEnumerator SlideDoor(Vector3 targetPosition)
    {
        _isAnimating = true;
        Vector3 startPosition = _doorTransform.localPosition; // Posisi awal pintu
        float time = 0f;
 
        while (time < _duration)
        {
            time = time + Time.deltaTime;
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, time / _duration); // Interpolasi posisi pintu
            _doorTransform.localPosition = position;
            yield return null;
        }
 
        _doorTransform.localPosition = targetPosition; // Mengatur posisi akhir pintu
        _isAnimating = false;
    }
}
