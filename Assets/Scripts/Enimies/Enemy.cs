using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected SpriteRenderer spriteRenderer;
    private FlashWhite flashWhite;
    [SerializeField] protected int lives;
    [SerializeField] protected int maxLives;
    [SerializeField] protected int damage;
    [SerializeField] protected int experienceToGive;
    protected ObjectPooler destroyEffectPool;

    protected AudioSource hitSound;
    protected AudioSource destroySound;

    protected float speedX = 0;
    protected float speedY = 0;

    public virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public virtual void OnEnable()
    {
        lives = maxLives;
    }
    public virtual void Start()
    {
        flashWhite = GetComponent<FlashWhite>();
    }

    public virtual void Update()
    {
        transform.position += new Vector3(speedX * Time.deltaTime, speedY * Time.deltaTime);

    }

    public virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player) player.TakeDamage(damage);

        }
    }

    public virtual void TakeDamage(int damage)
    {
        lives -= damage;
        if (lives > 0)
        {
            flashWhite.Flash();
            AudioManager.Instance.PlayModifiedSound(hitSound);

        }
        else
        {
            GameObject destroyEffect = destroyEffectPool.GetPooledObject();
            destroyEffect.transform.position = transform.position;
            destroyEffect.transform.rotation = transform.rotation;
            destroyEffect.SetActive(true);

            PlayerController.Instance.GetExperience(experienceToGive);

            AudioManager.Instance.PlayModifiedSound(destroySound);
            gameObject.SetActive(false);
        }

    }
}
