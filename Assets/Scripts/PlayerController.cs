using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    private Rigidbody2D rb;
    [SerializeField] private Vector2 playerDirection;
    [SerializeField] private float moveSpeed = 2f;
    private FlashWhite flashWhite;
    public bool isBoosting;

    [SerializeField] private float maxEnergy;
    [SerializeField] private float energy;
    [SerializeField] private float energyRegen;
    [SerializeField] private int maxHealth;
    [SerializeField] private int health;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private ParticleSystem engineEffect;
    private ObjectPooler destroyEffectPool;
    private Animator animator;

    [SerializeField] private int experience;
    [SerializeField] private int currentLevel;
    [SerializeField] private int maxLevel;
    [SerializeField] private List<int> playerLevels;


    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        flashWhite = GetComponent<FlashWhite>();
        destroyEffectPool = GameObject.Find("Boom1Pool").GetComponent<ObjectPooler>();

        isBoosting = false;

        for (int i = playerLevels.Count; i < maxLevel; i++)
        {
            playerLevels.Add(Mathf.CeilToInt(playerLevels[playerLevels.Count - 1] * 1.1f + 16));
        }

        energy = maxEnergy;
        UIController.Instance.UpdateEnergySlider(energy, maxEnergy);

        health = maxHealth;
        UIController.Instance.UpdateHealthSlider(health, maxHealth);

        experience = 0;
        UIController.Instance.UpdateExperienceSlider(experience, playerLevels[currentLevel]);



    }

    void Update()
    {
        if (Time.timeScale > 0f)
        {
            float directionX = Input.GetAxisRaw("Horizontal");
            float directionY = Input.GetAxisRaw("Vertical");
            animator.SetFloat("moveX", directionX);
            animator.SetFloat("moveY", directionY);
            playerDirection = new Vector2(directionX, directionY).normalized;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Fire2"))
            {
                EnterBoosting();
            }
            else if (Input.GetKeyUp(KeyCode.Space) || Input.GetButtonUp("Fire2"))
            {
                ExitBoosting();
            }

            if (Input.GetKeyDown(KeyCode.RightShift) || Input.GetButtonDown("Fire1"))
            {
                PhaserWeapon.Instance.Shooting();
            }

        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(playerDirection.x * moveSpeed, playerDirection.y * moveSpeed);

        if (isBoosting)
        {
            if (energy >= 0.2f) energy -= 0.2f;  // can change it to 0.5f
            else ExitBoosting();
        }
        else
        {
            if (energy <= maxEnergy)
            {
                energy += energyRegen;
            }
        }

        UIController.Instance.UpdateEnergySlider(energy, maxEnergy);
    }

    private void EnterBoosting()
    {
        if (energy > 10)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.speedUp);
            animator.SetBool("boosting", true);
            GameManager.Instance.SetWorldSpeed(7f);
            isBoosting = true;
            engineEffect.Play();
        }
    }


    public void ExitBoosting(bool playSound = true)
    {
        animator.SetBool("boosting", false);
        GameManager.Instance.SetWorldSpeed(1f);
        isBoosting = false;

        if (playSound)
        {
            AudioManager.Instance.PlaySound(AudioManager.Instance.encounter);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Asteroid asteroid = collision.gameObject.GetComponent<Asteroid>();
            if (asteroid != null) asteroid.TakeDamage(1, false);
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null) enemy.TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UIController.Instance.UpdateHealthSlider(health, maxHealth);
        AudioManager.Instance.PlaySound(AudioManager.Instance.hit);

        flashWhite.Flash();
        if (health <= 0)
        {
            ExitBoosting();
            GameManager.Instance.SetWorldSpeed(0f);
            gameObject.SetActive(false);
            GameObject destroyEffect = destroyEffectPool.GetPooledObject();
            destroyEffect.transform.position = transform.position;
            destroyEffect.transform.rotation = transform.rotation;
            destroyEffect.SetActive(true);

            GameManager.Instance.GoToGameOverScene();
            AudioManager.Instance.PlaySound(AudioManager.Instance.ice);
        }
    }

    public void GetExperience(int exp)
    {
        experience += exp;
        UIController.Instance.UpdateExperienceSlider(experience, playerLevels[currentLevel]);
        if(experience >= playerLevels[currentLevel]) LevelUp();

    }

    public void LevelUp()
    {
        experience -= playerLevels[currentLevel];
        if (currentLevel < maxLevel) currentLevel++;
        UIController.Instance.UpdateExperienceSlider(experience, playerLevels[currentLevel]);
        PhaserWeapon.Instance.LevelUp();
        maxHealth++;
        health += 1;
        UIController.Instance.UpdateHealthSlider(health, maxHealth);
    }
}
