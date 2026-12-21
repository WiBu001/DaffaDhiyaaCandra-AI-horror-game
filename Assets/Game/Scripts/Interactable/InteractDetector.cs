using UnityEngine;
 
public class InteractDetector : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacter _owner; // Referensi ke karakter pemilik detektor

    [SerializeField]
    private float _detectorDistance; // Jarak maksimal deteksi interaksi

    [SerializeField]
    private Vector3 _detectorBoxSize = Vector3.one; // Ukuran kotak deteksi interaksi

    [SerializeField]
    private LayerMask _interactableLayer; // Layer yang dapat dideteksi
 
    private IInteractable _detectedInteractable; // Objek interaktif yang terdeteksi
    private bool _isInteracting; // Status apakah sedang berinteraksi
    public bool Enabled { get; private set; } = true; // Status apakah detektor aktif

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Transform cameraTransform = Camera.main.transform;

        if(Enabled == true)
        {
            bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position, _detectorBoxSize * 0.5f, cameraTransform.forward, out RaycastHit hit, Quaternion.identity, _detectorDistance, _interactableLayer);
            if (isDetectingInteractable)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * hit.distance);
                Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * hit.distance, _detectorBoxSize);
            }
            else
            {
                Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * _detectorDistance);
                Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * _detectorDistance, _detectorBoxSize);
            }
        }
    }

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled; // Mengaktifkan atau menonaktifkan detektor
    }

    private void Update()
    {
        UpdateDetection();
    }

    private void UpdateDetection()
    {
        if (_isInteracting) // Cek apakah sedang dalam proses interaksi
        {
            _isInteracting = false;
            return;
        }

        if(Enabled == true)
        {
            Transform cameraTransform = Camera.main.transform;
            bool isDetectingInteractable = Physics.BoxCast(cameraTransform.position, _detectorBoxSize * 0.5f, cameraTransform.forward, out RaycastHit hit, Quaternion.identity, _detectorDistance, _interactableLayer);

            if (isDetectingInteractable)
            {
                IInteractable interactable = hit.collider.gameObject.GetComponent<IInteractable>();
                if(interactable != null)
                {
                    _detectedInteractable = interactable; // Menyimpan objek interaktif yang terdeteksi
                    HUDManager.Instance.InteractionInfoUI.SetNameText(_detectedInteractable.Name);
                    HUDManager.Instance.InteractionInfoUI.SetVisible(true);
                    HUDManager.Instance.CrosshairUI.SetHighlight(true);
                }
            }
            else
            {
                HUDManager.Instance.InteractionInfoUI.SetVisible(false);
                HUDManager.Instance.CrosshairUI.SetHighlight(false);
            }
        }
    }

    public void Interact()
    {
        if(_detectedInteractable != null && Enabled == true)
        {
            _detectedInteractable.Interact(_owner); // Memanggil fungsi interaksi pada objek yang terdeteksi
            _detectedInteractable = null;
            _isInteracting = true;
            HUDManager.Instance.InteractionInfoUI.SetVisible(false);
            HUDManager.Instance.CrosshairUI.SetHighlight(false);
        }
    }
}
