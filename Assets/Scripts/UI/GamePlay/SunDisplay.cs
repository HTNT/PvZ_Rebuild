using UnityEngine;
using TMPro;
using PVZ_MVS.Scripts.Managers;
namespace PVZ_MVS.Scripts.UI
{
    public class SunDisplay : MonoBehaviour
    {
        [SerializeField] SunManager _sunManager;
        [SerializeField] TMP_Text _text;

        private void Awake() => GardenArt.Sun(_text);

        private void OnEnable()
        {
            if (_sunManager == null || _text == null) return;
            _sunManager.OnSunChanged += Refresh;
            Refresh(_sunManager.CurrentSun);
        }

        private void OnDisable()
        {
            if (_sunManager != null) _sunManager.OnSunChanged -= Refresh;
        }

        private void Refresh(int amount)
        {
            _text.text = amount.ToString();
        }
    }
}