using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCharecter : MonoBehaviour
{
    private Transform cam;
    public Transform character;


    private Vector3 offset;
    public float sens = 240;
    public float minAngle = -75;
    public float maxAngle = 75;


    private float x;
    private float y;

    void Awake()
    {
        cam = GetComponent<Transform>();
        
    }
    void Start()
    {
        offset = cam.position - character.position;
    }
    void LateUpdate()
    {
        Rotate();
    }
    Vector3 InputAxis()
    {
        x += Input.GetAxis("Mouse X")*sens*Time.deltaTime;
        y -= Input.GetAxis("Mouse Y")*sens * Time.deltaTime;
        y = Mathf.Clamp(y, minAngle, maxAngle);
        return new Vector3(y, x, 0);
        
    }  
    void Rotate()
    {
        cam.localEulerAngles = InputAxis();
        cam.position = cam.localRotation * offset + character.position;
    }
}
