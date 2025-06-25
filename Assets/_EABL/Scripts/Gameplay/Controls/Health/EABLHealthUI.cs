using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using AYellowpaper;
using UnityEngine;
using UnityEngine.UI;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    public class EABLHealthUI : EABLBaseMono
    {
        [SerializeField] private InterfaceReference<IEABLHealthProvider> _healthProvider;
        //[SerializeField] private Image _healthImage;
        [SerializeField] private Slider hpSlider;
        private EABLHealth _health;
        
        private IEnumerator Start()
        {
            yield return new WaitForSeconds(0.2f);
            
            _health = _healthProvider.Value.GetHealthComponent();
            
            _health.OnDamageAction += UpdateUI;
            _health.OnHealAction += UpdateUI;
        }

        protected virtual void UpdateUI(float amount, float current)
        {
            //_healthImage.fillAmount = _health.GetPercentage();
            hpSlider.value = _health.GetPercentage();
            
        }
    }
}