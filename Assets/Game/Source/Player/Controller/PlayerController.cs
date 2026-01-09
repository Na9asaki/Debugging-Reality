using Game.Source.Player.Controller;
using Game.Source.Player.Interactions;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Movement _movement;
    [SerializeField] private CameraLook _look;
    [SerializeField] private InteractProvider _interactProvider;
    
    private PCInput _input;
    
    public void Init()
    {
        _input = new PCInput();
        _movement.Init(_input);
        _look.Init(_input);
        _interactProvider.Init(_input);
    }

    public void Activate()
    {
        _input.Enable();
        _interactProvider.enabled = true;
    }

    public void Deactivate()
    {
        _input.Disable();
        _interactProvider.enabled = false;
    }
}
