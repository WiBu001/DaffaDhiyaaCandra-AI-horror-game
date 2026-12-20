using System.Collections;
using UnityEngine;
 
public class HidingCloset : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name; // Nama lemari persembunyian

    [SerializeField]
    private Transform _hidePosition; // Posisi karakter saat bersembunyi

    [SerializeField]
    private Transform _unhidePosition; // Posisi karakter saat keluar dari persembunyian

    [SerializeField]
    private float _duration = 1; // Durasi animasi masuk dan keluar lemari

    [SerializeField]
    private Door _door; // Referensi ke komponen pintu lemari
 
    private PlayerCharacter _hidingPlayer; // Referensi ke karakter yang sedang bersembunyi
    private Coroutine _hideCoroutine; // Coroutine animasi masuk lemari
    private Coroutine _unhideCoroutine; // Coroutine animasi keluar lemari
 
    public string Name => _name;
    public void Interact(PlayerCharacter character)
    {
        if (_hidePosition != null && _unhidePosition != null && _door != null)
        {
            _hidingPlayer = character;
            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine); // Menghentikan coroutine yang sedang berjalan
            }
            _hideCoroutine = StartCoroutine(Hide());
        }
    }

    public IEnumerator Hide()
    {
        _hidingPlayer.SetIsHiding(true); // Mengatur status bersembunyi karakter
        _hidingPlayer.Camera.SetCameraInputEnabled(false); // Menonaktifkan input kamera
        _hidingPlayer.Movement.SetEnabled(false); // Menonaktifkan pergerakan karakter
        _hidingPlayer.InteractDetector.SetEnabled(false); // Menonaktifkan detektor interaksi
        _hidingPlayer.Camera.ResetCameraRotation(); // Mereset rotasi kamera

        _door.Open();
        yield return new WaitWhile(() => _door.IsAnimating); // Menunggu animasi pintu selesai    

        float time = 0f;
        Vector3 startPosition = _hidingPlayer.transform.position; // Posisi awal karakter
        float startRotation = _hidingPlayer.Camera.PanAxis; // Rotasi awal kamera

        while(time < _duration)
        {
            time = time + Time.deltaTime;
            _hidingPlayer.transform.position = Vector3.Lerp(startPosition, _hidePosition.position, time / _duration); // Interpolasi posisi karakter
            float panAxis = Mathf.Lerp(startRotation, _hidePosition.eulerAngles.y, time / _duration); // Interpolasi rotasi kamera
            _hidingPlayer.Camera.SetPanAxisValue(panAxis);
            yield return null;
        }

        _hidingPlayer.transform.position = _hidePosition.position;
        _hidingPlayer.transform.rotation = _hidePosition.rotation;
        _door.Close();

        yield return new WaitWhile(() => _door.IsAnimating); // Menunggu animasi pintu selesai

        _hidingPlayer.Input.OnInteractInput.AddListener(StopHiding); // Mendaftarkan fungsi StopHiding ke event interaksi
    }

    public void StopHiding()
    {
        if (_unhideCoroutine != null)
        {
            StopCoroutine(_unhideCoroutine); // Menghentikan coroutine yang sedang berjalan
        }
        StartCoroutine(Unhide());
    }

    public IEnumerator Unhide()
    {
        _hidingPlayer.Input.OnInteractInput.RemoveListener(StopHiding); // Menghapus fungsi StopHiding dari event interaksi

        _door.Open();
        yield return new WaitWhile(() => _door.IsAnimating); // Menunggu animasi pintu selesai
 
        float time = 0f;
        Vector3 startPosition = _hidingPlayer.transform.position; // Posisi awal karakter
        float startRotation = _hidingPlayer.Camera.PanAxis; // Rotasi awal kamera

        while (time < _duration)
        {
            time = time + Time.deltaTime;
            _hidingPlayer.transform.position = Vector3.Lerp(startPosition, _unhidePosition.position, time / _duration); // Interpolasi posisi karakter
            float panAxis = Mathf.Lerp(startRotation, _unhidePosition.eulerAngles.y, time / _duration); // Interpolasi rotasi kamera
            _hidingPlayer.Camera.SetPanAxisValue(panAxis);
            yield return null;
        }

        _hidingPlayer.transform.position = _unhidePosition.position;
        _hidingPlayer.transform.rotation = _unhidePosition.rotation;

        _door.Close();
 
        _hidingPlayer.Camera.SetCameraInputEnabled(true); // Mengaktifkan kembali input kamera
        _hidingPlayer.Movement.SetEnabled(true); // Mengaktifkan kembali pergerakan karakter
        _hidingPlayer.InteractDetector.SetEnabled(true); // Mengaktifkan kembali detektor interaksi
        _hidingPlayer.SetIsHiding(false); // Mengatur status bersembunyi karakter
        _hidingPlayer = null;
 
        yield return new WaitWhile(() => _door.IsAnimating); // Menunggu animasi pintu selesai
    }
}
