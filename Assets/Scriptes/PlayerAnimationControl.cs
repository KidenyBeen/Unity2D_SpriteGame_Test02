using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerAnimationControl : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public SpriteRenderer headSprite;
    public GameObject head;
    public float moveSpeed;
    public float blendSpeed;   //blend 제어
    public int jumpCount;
    public GameObject bullet;
    public Transform bulletSpawnPosition;
    public Transform lookFowrd;
    public bool damageIng;
    Rigidbody2D rg;
    // Start is called before the first frame update
    void Start()
    {
        damageIng = true;
        jumpCount = 2;
        blendSpeed = 0;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rg = GetComponent<Rigidbody2D>();
        moveSpeed = 1000.0f;
    }

    // Update is called once per frame
    void Update()
    {

        float moveDirection = 0.0f;
        blendSpeed = 0.0f;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0; // Z 좌표는 0으로 설정하여 2D 평면 위에 있도록 합니다

        float mouseX = mousePosition.x - transform.position.x;
        float mouseY = mousePosition.y - transform.position.y;


        // 마우스 위치의 X, Y 좌표를 정규화 (0~1 사이로 변환)
        mouseX = Mathf.Clamp(mouseX ,-1.0f,1.0f);
        mouseY = Mathf.Clamp(mouseY ,-1.0f,1.0f);

        if (Input.GetKey(KeyCode.A))
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                blendSpeed = 1.0f;
            }
            else
            {
                blendSpeed = 0.5f;
            }
            moveDirection = -1.0f;
        }
        if(Input.GetKey(KeyCode.D)) 
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                blendSpeed = 1.0f;
            }
            else
            {
                blendSpeed = 0.5f;
            }
            moveDirection = 1.0f;
        }
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount >0)
        {
            rg.AddForce(new Vector2(0.0f, 400.0f));
            jumpCount--;
        }

        if(Input.GetMouseButtonDown(0)) 
        {
            GameObject bullets =Instantiate(bullet, bulletSpawnPosition.position,bulletSpawnPosition.rotation);
            Rigidbody2D RG = bullets.GetComponent<Rigidbody2D>();
            Vector2 fo = new Vector2(lookFowrd.position.x - bulletSpawnPosition.position.x, lookFowrd.position.y - bulletSpawnPosition.position.y).normalized;

            RG.velocity = fo*5;
            print(RG.velocity);
        }

        if (mouseX < 0.0f)
        {
            spriteRenderer.flipX = true;    //플립 회전
            head.transform.rotation = Quaternion.Euler(0, 180, 0);  //실제 오브젝트 또한 회전시켜줘야 대가리가 잘 따라간다.

        }
        else
        {
            spriteRenderer.flipX = false;
            head.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if(Input.GetKeyDown(KeyCode.Escape)) 
        {
            Application.Quit();
        }
        // Animator의 BlendTree 변수에 마우스 좌표값 전달
        animator.SetFloat("MouseX", mouseX);
        animator.SetFloat("MouseY", mouseY);
        animator.SetFloat("Blend", blendSpeed);
        rg.velocity = new Vector2(moveSpeed * moveDirection * blendSpeed * Time.deltaTime, rg.velocity.y);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        print("바닥과 충돌했어:" + collision.gameObject.tag+collision.gameObject.layer);
        if(collision.gameObject.CompareTag("ground"))
            jumpCount = 2;
    }
    public void DamgeIn()
    {
        damageIng = false;
    }
    public void DamageOunt()
    {
        damageIng = true;
    }

}
