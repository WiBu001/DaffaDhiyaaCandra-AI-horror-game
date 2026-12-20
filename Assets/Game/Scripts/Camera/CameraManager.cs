using Unity.Cinemachine;
using UnityEngine;
 
public class CameraManager : MonoBehaviour
{
    [SerializeField]
    private CinemachinePanTilt _panTilt; // Referensi ke komponen pan tilt kamera

    [SerializeField]
    private CinemachineInputAxisController _cameraInput; // Referensi ke komponen input kamera
 
    public float PanAxis => _panTilt.PanAxis.Value; // Nilai rotasi horizontal kamera saat ini
 
    public void SetCameraInputEnabled(bool isActive)
    {
        _cameraInput.enabled = isActive; // Mengaktifkan atau menonaktifkan input kamera
    }
 
    public void ResetCameraRotation()
    {
        _panTilt.PanAxis.Value = 0; // Mereset rotasi horizontal kamera
        _panTilt.TiltAxis.Value = 0; // Mereset rotasi vertikal kamera
    }
 
    public void SetPanAxisValue(float panValue)
    {
        _panTilt.PanAxis.Value = panValue; // Mengatur nilai rotasi horizontal kamera
    }
 
    public void SetTiltAxisValue(float tiltValue)
    {
        _panTilt.TiltAxis.Value = tiltValue; // Mengatur nilai rotasi vertikal kamera
    }
}
