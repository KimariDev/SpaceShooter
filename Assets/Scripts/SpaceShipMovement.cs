using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceShipMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference dash;

    [Header("Movement Variables")]
    [SerializeField] float speed;

    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        dash.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        dash.action.started += OnDash;
    }

    private void OnDisable()
    {
        move.action.Disable();
        dash.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        dash.action.started -= OnDash;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = rawMovement * speed;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        throw new NotImplementedException();
    }
}
