using TMPro;
using UnityEngine;

namespace Game.Source.GlobalChanges.Changes
{
    public class StickerTextSetter : RuleChanger
    {
        [SerializeField] private string _text;
        [SerializeField] private TMP_Text _tmpText;
        public override void Apply()
        {
            _tmpText.text = _text;
        }
    }
}