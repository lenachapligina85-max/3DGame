using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSfera : MonoBehaviour
{
    private Rigidbody normaL;
    public float speed = 4f;

    private void Awake()
    {
        normaL = GetComponent<Rigidbody>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Moving();
    }
    private void Moving()
    {
        normaL.MovePosition(normaL.position + Vector3.right * speed * Time.deltaTime);
    }
}
