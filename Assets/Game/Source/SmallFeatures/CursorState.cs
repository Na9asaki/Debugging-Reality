using System;
using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class CursorState : MonoBehaviour
    {
        [SerializeField] private bool _enabledOnStart = true;

        public void Start()
        {
            if (_enabledOnStart)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void Hide()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Show()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}