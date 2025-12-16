
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class EnemyController : MonoBehaviour
{

    private Animator anim;
    public float velFactor=0.05f;
    public Vector2 currDir;

    public float maxX=25.0f;
    public float minX=-25.0f;
    public float minY=-25.0f;
    public float maxY=25.0f;
    public Boolean isAttacking;
    private Vector2 playerDirr;
    public float followCounter=0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currDir=new Vector2(1,0);
        playerDirr=new Vector2(0,0);
    }

    private void OnEnable(){
        
        anim=gameObject.GetComponent<Animator>();
    }

    private void OnAttackStart(InputAction.CallbackContext context)
    {
        anim.SetBool("isAttack",true);
        Invoke("EndAttack",0.667f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("PlayerDetectionZone")){
            playerDirr=(collision.transform.position-transform.position).normalized;
            followCounter=0.5f;
        }
        if(collision.CompareTag("HitZone")&&isAttacking)
            collision.SendMessage("Hit");
    }

    void Hit()
    {
        
    }

    void HitEffectOver()
    {
        
    }

    private void EndAttack()
    {
        anim.SetBool("isAttack",false);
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
        if(followCounter<=0.0f) playerDirr=new Vector2(0,0);
        anim.SetFloat("X",currDir.x);
        anim.SetFloat("Y",-currDir.y);
        Vector2 velocity=playerDirr.normalized*velFactor*Time.deltaTime;
        if(!WithinBounds()) velocity=new Vector2(0,0);
        if(velocity.sqrMagnitude>0.0f) {
            currDir=velocity.normalized;
            anim.SetBool("isMoving",true);
        }
        else anim.SetBool("isMoving",false);
        anim.SetFloat("velX",velocity.x);
        anim.SetFloat("velY",-velocity.y);
        transform.position=new Vector2(transform.position.x+velocity.x,transform.position.y+velocity.y);
        if(followCounter>0.0f) followCounter-=Time.deltaTime;
        else followCounter=0.0f;
    }
}
