using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Source.Player.Interactions
{
    public class TutorialPartService : MonoBehaviour
    {
        [SerializeField] private Image _chosshair;

        public void Show()
        {
            _chosshair.gameObject.SetActive(true);
        }

        public void Hide()
        {
            _chosshair.gameObject.SetActive(false);
        }
    }
}