using Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool isRiding = false;
    public GameObject ant;
    private CharacterController controller;
    public CameraController cameraController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cameraController = GetComponent<CameraController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isRiding)
        {
            transform.position = ant.transform.position;
        }
    }

    public void startRiding()
    {
        controller.enabled = false;
        isRiding = true;
        cameraController.SetZoom(10f);
    }
}
