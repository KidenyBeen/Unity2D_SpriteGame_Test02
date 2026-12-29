using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    public GameObject target;
    public bool collisioCntinue;
    public float tcollisionTimeCheck;
    public float turnTime;
    public Animator animator;
    public bool dmageIng;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        dmageIng = true;
        collisioCntinue = false;
        turnTime = 0.0f;
        tcollisionTimeCheck = 0.0f;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        turnTime += Time.deltaTime;
        if (turnTime > 2.0f)
        {
            Quaternion perviousRotation = transform.rotation;
            print(" 뱀이 위치를 계속 바꾸고 있어.");
            Vector3 targetLook = (target.transform.position - transform.position);
            Quaternion tRotation = Quaternion.LookRotation(targetLook, Vector3.fwd);

            tRotation.x = 0.0f;
            tRotation.y = 0.0f;
            perviousRotation.x = 0.0f;
            perviousRotation.y = 0.0f;
            transform.rotation = tRotation;
            if (tRotation.z - perviousRotation.z >= 0.0f)
            {
                transform.Rotate(Vector3.forward, 180);
            }
            else
            {
                transform.Rotate(Vector3.forward, -180);
            }
            turnTime = 0.0f;
        }
        print("플레이어의 위치 좌표가 변경중이야"+target.transform.position);
        tcollisionTimeCheck += Time.deltaTime;
        transform.Translate(Vector3.up*Time.deltaTime*10.0f);
        if (tcollisionTimeCheck > 0.4f)
        {
            collisioCntinue = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerAnimationControl playerAnimationControl = collision.GetComponent<PlayerAnimationControl>();
            if (playerAnimationControl.damageIng)
            {
                playerAnimationControl.animator.SetTrigger("Damage");
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        tcollisionTimeCheck = 0.0f;
        if (collision.gameObject.CompareTag("ground") && !collisioCntinue)  //이 ground는 TileMap에 있는 ground가 아닌 겉에있는 맵을 의미한다.
        {
            Quaternion perviousRotation = transform.rotation;
            print(" 뱀이 위치를 계속 바꾸고 있어.");
            Vector3 targetLook = (target.transform.position - transform.position);
            Quaternion tRotation = Quaternion.LookRotation(targetLook,Vector3.fwd);
           
            tRotation.x = 0.0f;
            tRotation.y = 0.0f;
            perviousRotation.x = 0.0f;
            perviousRotation.y = 0.0f;
            transform.rotation = tRotation;
            if (tRotation.z - perviousRotation.z >= 0.0f)
            {
                transform.Rotate(Vector3.forward,180);
            }
            else 
            {
                transform.Rotate(Vector3.forward, -180);
            }
            collisioCntinue = true;
        }
    }
    public void DamgeIn()
    {
        dmageIng = false;
    }
    public void DamageOut()
    {
        dmageIng = true;
    }
}
