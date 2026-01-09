using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Memory/Card Set")]
public class CardSet : ScriptableObject
{
    public List<Sprite> sprites; // уникальные лицевые спрайты
    public Sprite backSprite; // общая рубашка
}