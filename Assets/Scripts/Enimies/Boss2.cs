using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2 : Enemy
{
    private bool charging = true;
    private Animator animator;

    public override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
    }
    public override void OnEnable()
    {
        base.OnEnable();
        EnterIdleState();
    }
    public override void Start()
    {
        base.Start();
        destroyEffectPool = GameObject.Find("Boom3Pool").GetComponent<ObjectPooler>();
        hitSound = AudioManager.Instance.hitArmor;
        destroySound = AudioManager.Instance.boom2;
    }

    public override void Update()
    {
        base.Update();
        if (transform.position.y > 4 || transform.position.y < -4)
        {
            speedY *= -1f;
        }

        float playerPositionX = PlayerController.Instance.transform.position.x;

        if (transform.position.x > 7.5f)
        {
            EnterIdleState();
        }
        else if (transform.position.x <= -5f || transform.position.x < playerPositionX)
        {
            EnterChargeState();
        }
    }

    private void EnterIdleState()
    {
        if (charging)
        {
            charging = false;
            speedX = 0.2f;
            speedY = Random.Range(-1.2f, 1.2f);
            animator.SetBool("charging", false);
        }
    }

    private void EnterChargeState()
    {
        if (!charging)
        {
            charging = true;
            speedX = Random.Range(2f, 3.5f);
            speedY = 0f;
            animator.SetBool("charging", true);
        }
    }
}
