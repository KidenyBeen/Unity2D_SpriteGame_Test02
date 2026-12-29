using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject,3.0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
           
            EnemyAnimation enemyAnimation = collision.gameObject.GetComponentInParent<EnemyAnimation>();
            if(enemyAnimation.dmageIng)
                enemyAnimation.animator.SetTrigger("Damage");
            Destroy(gameObject);
        }
    }
}
