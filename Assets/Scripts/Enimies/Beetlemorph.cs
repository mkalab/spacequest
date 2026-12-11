using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Beetlemorph : Enemy
{
    [SerializeField] private Sprite[] sprites;
    private float timer;
    private float frequency;
    private float amplitude; // bien do dao dong
    public float centerY;


    public override void OnEnable()
    {
        base.OnEnable();
        timer = transform.position.y;
        frequency = Random.Range(0.3f, 2f);
        amplitude = Random.Range(0.8f, 3.5f);
        centerY = transform.position.y;
    }
    public override void Start()
    {
        base.Start();
        spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        destroyEffectPool = GameObject.Find("BeetlePopPool").GetComponent<ObjectPooler>();
        speedX = Random.Range(-0.8f, -1.5f);
        hitSound = AudioManager.Instance.beetleHit;
        destroySound = AudioManager.Instance.beetleDestroy;

    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;
        float sine = Mathf.Sin(timer * frequency) * amplitude;   // cttq ham sin: y = A * sin(Bx - C) + D 
        transform.position = new Vector3(transform.position.x, sine + centerY);
    }
}
