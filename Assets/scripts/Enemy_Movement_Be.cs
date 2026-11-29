using UnityEngine;
using System.Collections;

public class Enemy_RollMovement : MonoBehaviour
{   
    [Header("滾動衝刺設定")]
    public float lungeSpeed = 12f;     // 滾動衝刺的速度
    public float lungeDuration = 0.6f; // 每次滾動持續的時間
    public float waitDuration = 1.5f;  // 滾到定位後，停在原地不動的時間

    private Rigidbody2D rb;
    private Transform player;

    // 狀態判斷（刪掉了 isReturning）
    private bool isChasing = false;
    private bool isAttacking = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. 正在衝刺或停頓冷卻中，Update 不干涉
        if (isAttacking) return;

        // 2. 只要玩家在視野範圍內，就直接啟動下一次滾動衝刺
        if (isChasing && player != null)
        {
            StartCoroutine(RollAttack());
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // 滾動衝刺 -> 停頓 協程
    private IEnumerator RollAttack()
    {
        isAttacking = true;

        // 鎖定當下玩家的方向進行滾動衝刺
        Vector2 lungeDirection = (player.position - transform.position).normalized;
        rb.linearVelocity = lungeDirection * lungeSpeed;

        // 等待滾動時間結束
        yield return new WaitForSeconds(lungeDuration);

        // 煞車！停在原地不動
        rb.linearVelocity = Vector2.zero;

        // 在原地等待一段時間（這段期間玩家可以趁機打牠）
        yield return new WaitForSeconds(waitDuration);

        // 結束這次循環，Update 會立刻判斷玩家還在不在，決定要不要滾下一次
        isAttacking = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (player == null)
            {
                player = collision.transform;
            }
            isChasing = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            isChasing = false;
        }
    }
}

