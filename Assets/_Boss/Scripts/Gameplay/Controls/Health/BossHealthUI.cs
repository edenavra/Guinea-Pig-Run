using System.Collections;
using Boss.Core;
using AYellowpaper;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
namespace _Boss.Scripts.Gameplay.Controls.Health
{
    public class BossHealthUI : BossBaseMono
    {
        [SerializeField] private InterfaceReference<IBossHealthProvider> _healthProvider;
        //[SerializeField] private Image _healthImage;
        [SerializeField] private Slider hpSlider;
        private BossHealth _health;
        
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