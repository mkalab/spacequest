using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhaserBullet : MonoBehaviour
{
    PhaserWeapon pWeapon;

    void Start()
    {
        pWeapon = PhaserWeapon.Instance;

    }
    void Update()
    {
        transform.position += new Vector3(pWeapon.stats[pWeapon.weaponLevel].speed * Time.deltaTime, 0f);
        if (transform.position.x > 9f)
        {
            gameObject.SetActive(false);
        }
    }

    void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Obstacle"))
        {
            Asteroid asteroid = collision2D.gameObject.GetComponent<Asteroid>();
            if (asteroid != null)
            {
                asteroid.TakeDamage(pWeapon.stats[pWeapon.weaponLevel].damage, true);
            }
            gameObject.SetActive(false);
        }
        else if (collision2D.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision2D.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(pWeapon.stats[pWeapon.weaponLevel].damage);
            }
            gameObject.SetActive(false);
        }

        else if (collision2D.gameObject.CompareTag("Critter"))
        {
            gameObject.SetActive(false);
        }
    }
}
