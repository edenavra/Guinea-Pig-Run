using System;
using Boss.Core;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossPlayer : BossBaseMono
    {
        [SerializeField] private float _speed;
        public void Update()
        {
            CheckInput();
        }

        private void CheckInput()
        {
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");
            
            var direction = new Vector3(horizontal, vertical, 0).normalized;
            
            transform.position += direction * Time.deltaTime * _speed;
        }
    }
}