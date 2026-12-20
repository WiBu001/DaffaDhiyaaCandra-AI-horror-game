using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
public class RotatingDoor : Door
{
    [SerializeField]
    private float _openAngle; // Sudut rotasi pintu saat terbuka

    [SerializeField]
    private float _closedAngle; // Sudut rotasi pintu saat tertutup

    public override void Open()
    {
        if(_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine); // Menghentikan animasi yang sedang berjalan
        }
        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_openAngle));
        base.Open();
    }

    public override void Close()
    {
        if(_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine); // Menghentikan animasi yang sedang berjalan
        }
        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_closedAngle));
        base.Close();
    }

    private IEnumerator RotateDoor(float targetAngle)
    {
        _isAnimating = true;
        float startAngle = _doorTransform.localEulerAngles.y; // Sudut awal rotasi pintu
        float time = 0;

        while(time < _duration)
        {
            time = time + Time.deltaTime;
            float angle = Mathf.LerpAngle(startAngle, targetAngle, time/_duration); // Interpolasi sudut rotasi pintu
            _doorTransform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        _doorTransform.localRotation = Quaternion.Euler(0f, targetAngle, 0); // Mengatur rotasi akhir pintu
        _isAnimating = false;
    }
}
