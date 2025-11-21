using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputPlayer playerInput;
    private InputPlayer.OnFootActions onFoot;
    private NewPlayerMovement playerMovement;
    private PlayerLook look;
    void Awake()
    {
        playerInput = new InputPlayer();
        onFoot = playerInput.OnFoot;
        playerMovement = GetComponent<NewPlayerMovement>();
        onFoot.Jump.performed += ctx => playerMovement.Jump();
        look = GetComponent<PlayerLook>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        playerMovement.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }
    void LateUpdate()
    {
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        onFoot.Enable();
    }
    private void OnDisable()
    {
        onFoot.Disable();
    }
}
