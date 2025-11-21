using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float moveSpeed = 5f;
    public float rotateSpeed = 100f;

    public Transform camLookAtPivot;
    public Transform camLookAt;


    public Transform cameraTransform;


    private float inputX;
    private float inputY;
    private float inputMouseVertical;
    private float inputMouseHorizontal;



    private float cameraVerticalAngle = 0f; // Sudut vertikal kamera
    public float maxLookAngle = 80f; // Batas vertikal kamera

    private void Start()
    {
        // Ambil CharacterController secara otomatis jika belum di-assign
        if (controller == null)
            controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Movement();
        Rotate();
    }

    void Movement()
    {
        inputX = Input.GetAxis("Horizontal");
        inputY = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(inputX, 0, inputY);

        Vector3 moveCameraDirection = cameraTransform.TransformDirection(input);
        moveCameraDirection.y = 0;

        // Gerakkan player
        controller.SimpleMove(moveCameraDirection * moveSpeed * Time.deltaTime);
    }

    void Rotate()
    {

        inputMouseHorizontal = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        inputMouseVertical = Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;

        // Rotasi horizontal player
        transform.Rotate(0, inputMouseHorizontal, 0);

        // Rotasi vertical kamera (dibatasi agar tidak memutar berlebihan)
        cameraVerticalAngle -= inputMouseVertical;
        cameraVerticalAngle = Mathf.Clamp(cameraVerticalAngle, -maxLookAngle, maxLookAngle);

        cameraTransform.localRotation = Quaternion.Euler(cameraVerticalAngle, 0, 0);

        //inputMouseHorizontal = Input.GetAxis("Mouse X");
        //inputMouseVertical = Input.GetAxis("Mouse Y");

        //transform.eulerAngles += new Vector3(0, inputMouseHorizontal * rotateSpeed * Time.deltaTime, 0);
        //camLookAtPivot.eulerAngles += new Vector3(inputMouseVertical * rotateSpeed * Time.deltaTime,0,0);

        //cameraTransform.LookAt(camLookAt);
    }
}
