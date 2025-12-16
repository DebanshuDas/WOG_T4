using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{

    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction attackAction;
    private Animator anim;
    public float velFactor=0.05f;
    public Vector2 currDir;
    public Boolean isAttacking;
    public float maxX=25.0f;
    public float minX=-25.0f;
    public float minY=-25.0f;
    public float maxY=25.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currDir=new Vector2(1,0);
    }

    private void OnEnable(){
        moveAction=InputSystem.actions.FindAction("Move");
        sprintAction=InputSystem.actions.FindAction("Sprint");
        attackAction=InputSystem.actions.FindAction("Attack");
        attackAction.started+=OnAttackStart;
        sprintAction.started+=OnSprintStart;
        sprintAction.performed+=OnSprintEnd;
        anim=gameObject.GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("HitZone")&&isAttacking)
            collision.SendMessage("Hit");
    }

    private void OnSprintStart(InputAction.CallbackContext context)
    {
        velFactor*=2;
    }

    private void OnAttackStart(InputAction.CallbackContext context)
    {
        anim.SetBool("isAttack",true);
        isAttacking=true;
        Invoke("EndAttack",0.667f);
    }

    private void EndAttack()
    {
        anim.SetBool("isAttack",false);
        isAttacking=false;
    }

    private void OnSprintEnd(InputAction.CallbackContext context)
    {
        velFactor/=2;
    }

    bool WithinBounds()
    {
        float x=transform.position.x;
        float y=transform.position.y;
        if(y>maxY||y<minY) return false;
        if(x>maxX||x<minX) return false;
        return true;
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat("X",currDir.x);
        anim.SetFloat("Y",-currDir.y);
        Vector2 velocity=moveAction.ReadValue<Vector2>()*velFactor*Time.deltaTime;
        if(!WithinBounds()) velocity=new Vector2(0,0);
        if(velocity.sqrMagnitude>0.0f) {
            currDir=velocity.normalized;
            anim.SetBool("isMoving",true);
        }
        else anim.SetBool("isMoving",false);
        anim.SetFloat("velX",velocity.x);
        anim.SetFloat("velY",-velocity.y);
        transform.position=new Vector2(transform.position.x+velocity.x,transform.position.y+velocity.y);
    }
}
