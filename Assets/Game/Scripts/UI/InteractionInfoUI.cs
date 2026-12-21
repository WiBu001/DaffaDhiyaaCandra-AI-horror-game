using TMPro;
using UnityEngine;
using UnityEngine.UI;
 
public class InteractionInfoUI : MonoBehaviour
{
    [SerializeField]
    private GameObject _uiObject;

    [SerializeField]
    private TMP_Text _nameText; // Teks nama objek yang dapat diinteraksi
 
    // Mengaktifkan atau menonaktifkan tampilan UI informasi interaksi
    public void SetVisible(bool value)
    {
        _uiObject?.SetActive(value);
    }
 
    // Mengatur teks nama objek yang dapat diinteraksi dan memperbarui layout UI
    public void SetNameText(string text)
    {
        _nameText.text = text;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_uiObject.GetComponent<RectTransform>());
        Canvas.ForceUpdateCanvases();
    }
}
