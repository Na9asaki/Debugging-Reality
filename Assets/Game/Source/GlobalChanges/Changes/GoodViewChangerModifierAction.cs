using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Source.GlobalChanges.Changes
{
    public class GoodViewChangerModifierAction : ModifierAction
    {
        [SerializeField] private GameObject _goodsHided;
        [SerializeField] private GameObject _goodsNotHided;
        [SerializeField] private Flower _flower;
        [SerializeField] private MeshRenderer _flowersStates;
        [SerializeField] private Material _realMaterial;

        [SerializeField] private Image _icon;
        [SerializeField] private Image _site;
        [SerializeField] private Sprite _newIcon;
        [SerializeField] private Sprite _newSite;
        
        public override void Do()
        {
            _goodsHided.SetActive(false);
            _goodsNotHided.SetActive(true);
            
            _flower.Activate2();

            _flowersStates.material = _realMaterial;
            
            _icon.sprite = _newIcon;
            _site.sprite = _newSite;
        }
    }
}