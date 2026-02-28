using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    public GameObject currentInteractable;
    private PlayerControls input;
    private PlayerController controller;
    
    void Awake()
    {
        input = new PlayerControls();
        controller = GetComponent<PlayerController>();
    }
    private void OnEnable()
    {
        input.Player.Interact.started += OnInteract;
        input.Player.Enable();
    }

    void OnDisable()
    {
        input.Player.Interact.started -= OnInteract;
        input.Disable();
    }

    void OnInteract(InputAction.CallbackContext context)
    {
        if (currentInteractable.CompareTag("RideableAnt"))
        {
            controller.startRiding();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger)
        {
            currentInteractable = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.isTrigger && other.gameObject == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}