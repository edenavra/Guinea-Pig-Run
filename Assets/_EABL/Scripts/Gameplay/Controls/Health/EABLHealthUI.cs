using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.Player;
using EABL.Core;
//using AYellowpaper;
using UnityEngine;
using UnityEngine.UI;

namespace _EABL.Scripts.Gameplay.Controls.Health
{
    public class EABLHealthUI : EABLBaseMono
    {
        [SerializeField] private Slider hpSlider;
        private EABLHealth _health;
        
        private IEnumerator Start()
        {
            yield return new WaitForSeconds(0.2f);
            
            var healthHandler = GetComponentInParent<EABLHealthHandlerBase>();
            if (healthHandler == null)
            {
                EABLDebug.LogError("EABLHealthUI couldn't find a health handler in parent.");
                yield break;
            }

            if (hpSlider == null)
            {
                hpSlider = GetComponentInChildren<Slider>();
            }
            
            _health = healthHandler.GetHealth();
            
            _health.OnDamageAction += UpdateUI;
            _health.OnHealAction += UpdateUI;
            _health.OnDeathAction += () => UpdateUI(0, 0);
            _health.OnHealthInitialized += () => UpdateUI(0, _health.GetHP());
            
            UpdateUI(0, _health.GetHP());
        }

        protected virtual void UpdateUI(float amount, float current)
        {
            if (hpSlider != null)
                hpSlider.value = _health.GetPercentage();
        }
    }
}