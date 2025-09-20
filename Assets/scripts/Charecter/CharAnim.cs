using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharAnim : MonoBehaviour
{
    MoveCharacter move;
    public Animator anim;
    public float speedMove=1;
    
    void Awake()
    {
        anim = GetComponent<Animator>();
        move = GetComponent<MoveCharacter>();

    }

    private void OnEnable()
    {
          move.OnAiming += Aiming;
        move.OnCrouch += CroachingAnim;
        move.OnReadyForBattle += ReadyForBattleAnim;
    }
    public void CroachingAnim() 
    {
        anim.SetTrigger("isCrouching");
    }
    
    public void MoveAnim(Vector3 axis)
    {
        if (axis.sqrMagnitude>0)
        {
            if (Input.GetKey(KeyCode.LeftShift)) speedMove = 1f;
            else speedMove = 0.8f;
            anim.SetFloat("X", axis.x * speedMove, 0.2f, Time.deltaTime);
            anim.SetFloat("Z", axis.z * speedMove, 0.2f, Time.deltaTime);
        }
        else
        {
            anim.SetFloat("X", axis.x * 0, 0.2f, Time.deltaTime);
            anim.SetFloat("Z", axis.z * 0, 0.2f, Time.deltaTime);
        }
       
    }
    void ReadyForBattleAnim()
    {
        anim.SetTrigger("isReadyForBattle");
    }
    void Aiming(bool isAiming)
    {
        anim.SetBool("isAiming", true);
    }
}
