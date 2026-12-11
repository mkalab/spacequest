using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Critter1 : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] sprites;

    private float moveSpeed;
    private Vector3 targetPosition;

    private float moveTimer;
    private float moveInterval;
    private Quaternion targetRotation;
    private ObjectPooler zappedEffectPool;
    private ObjectPooler burnEffectPool;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        zappedEffectPool = GameObject.Find("Critter1_ZappedPool").GetComponent<ObjectPooler>();
        burnEffectPool   = GameObject.Find("Critter1_BurnPool").GetComponent<ObjectPooler>();
        
        spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        moveSpeed = Random.Range(0.5f, 3f);
        GenerateRandomPosition();
        moveInterval = Random.Range(0.1f, 2f);
        moveTimer = moveInterval;
    }

    // Update is called once per frame
    void Update()
    {
        if (moveTimer > 0)
        {
            moveTimer -= Time.deltaTime;
        }
        else
        {
            GenerateRandomPosition();
            moveInterval = Random.Range(0.3f, 2f);
            moveTimer = moveInterval;
        }

        targetPosition -= new Vector3(GameManager.Instance.adjustedWorldSpeed,0);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        Vector3 relativePos = targetPosition - transform.position;
        if (relativePos != Vector3.zero)
        {
            targetRotation = Quaternion.LookRotation(Vector3.forward, relativePos);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, (360 * 3) * Time.deltaTime);
        }
    }

    private void GenerateRandomPosition()
    {
        float RandomX = Random.Range(-5f, 5f);
        float RandomY = Random.Range(-5f, 5f);
        targetPosition = new Vector3(RandomX, RandomY);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))  // can change logic like in PhaserBullet when collide with bullet ex: increase lives of critter
        {
            GameObject zappedEffect = zappedEffectPool.GetPooledObject();
            zappedEffect.transform.position = transform.position;
            zappedEffect.transform.rotation = transform.rotation;
            zappedEffect.SetActive(true); // activate burn effect

            gameObject.SetActive(false);
            AudioManager.Instance.PlayModifiedSound(AudioManager.Instance.squished);
            GameManager.Instance.critterCounter++;
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            GameObject burnEffect = burnEffectPool.GetPooledObject();
            burnEffect.transform.position = transform.position;
            burnEffect.transform.rotation = transform.rotation;
            burnEffect.SetActive(true); // activate burn effect

            gameObject.SetActive(false);
            AudioManager.Instance.PlayModifiedSound(AudioManager.Instance.burn);
            GameManager.Instance.critterCounter++;
        }

    }
}
