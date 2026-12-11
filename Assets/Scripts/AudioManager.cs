using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;


    public AudioSource ice;
    public AudioSource speedUp;
    public AudioSource hit;
    public AudioSource pause;
    public AudioSource unpause;
    public AudioSource encounter;
    public AudioSource hitRock;
    public AudioSource shoot;
    public AudioSource boom2;
    public AudioSource squished;
    public AudioSource burn;
    public AudioSource hitArmor;
    public AudioSource bossCharge;
    public AudioSource bossSpawn;
    public AudioSource swipe; // not in used yet
    public AudioSource beetleHit;
    public AudioSource beetleDestroy;
    public AudioSource locustHit;
    public AudioSource locustDestroy;
    public AudioSource locustCharge;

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

    public void PlaySound(AudioSource sound)
    {
        sound.Stop();  //make sure the sound stop in the beginning
        sound.Play();
    }

    public void PlayModifiedSound(AudioSource sound)
    {
        sound.pitch = Random.Range(0.7f, 1.3f);
        sound.Stop();  //make sure the sound stop in the beginning
        sound.Play();
    }
}
