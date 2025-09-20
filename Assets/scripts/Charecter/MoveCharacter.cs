using System;
using System.Collections.Generic;
using UnityEngine;


public class MoveCharacter : MonoBehaviour  
{
    private CharAnim anim;
    private CameraCharecter cam;
    private Rigidbody normaL;
    public float speed = 5.1f;
    public float forceJump = 6f;
    private Transform camTrans;
    private Vector3 forward;
    private Vector3 Axis;
    private bool IsCrouching;
    public event Action OnCrouch;
    public event Action OnReadyForBattle;
    public event Action<bool> OnAiming;
    private void Awake()
    {
        normaL = GetComponent<Rigidbody>();
        camTrans = FindObjectOfType<CameraCharecter>().transform;
        cam = FindObjectOfType<CameraCharecter>();
        anim = GetComponent<CharAnim>();
    }


    void Update()
    {
        Jumping();
        anim.MoveAnim(Axis);
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            OnCrouch?.Invoke();
        }
        if (Input.GetKeyDown(KeyCode.LeftAlt))
        {
            OnReadyForBattle?.Invoke();
        }
                 OnAiming?.Invoke(Input.GetMouseButton(1)); 
       
    }
    
    Vector3 ChekDirection()
    {
        forward = Vector3.ProjectOnPlane(camTrans.forward,Vector3.up); 
        Vector3 right = Vector3.ProjectOnPlane(camTrans.right,Vector3.up);
        Axis = InputAxis();
        Vector3 newDirection = ((Axis.x * right) + (Axis.z * forward)).normalized;
        return newDirection;
    }
    void FixedUpdate()
    {
        Vector3 newDirection = ChekDirection();
        Moving(newDirection);
        Rotating(forward);
    }
    void Rotating(Vector3 forward)
    {
        Quaternion rotate = Quaternion.LookRotation(forward, Vector3.up);
        normaL.MoveRotation(rotate); 
     }

    
    private void Moving(Vector3 Axis)
    {
        if (Input.GetKey(KeyCode.LeftShift)) speed = 10;
        else speed = 5;
            normaL.MovePosition(normaL.position + Axis * speed * Time.deltaTime);
        
    }
    private Vector3 InputAxis() 
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        return new Vector3(x, 0, z);
    }
    void Jumping()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            normaL.AddForce(Vector3.up * forceJump, ForceMode.Impulse);
        }
    }

    
}
