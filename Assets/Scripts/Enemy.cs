using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class Enemy : MonoBehaviour {

	public GameObject deathEffect;

	private float health = 4f;

    //public int EnemiesAlive = 0;

    public GameObject gm;

    private SpriteRenderer spriteRenderer;
    public Sprite damaged;

    public AudioSource audio;

    public AudioClip[] fish_noises;
    private AudioClip fish_noise;

    public AudioClip[] death_noises;
    private AudioClip death_noise;

    void Start ()
	{
        Invoke("PlayFishNoises", (UnityEngine.Random.Range(5f, 17f)));
        audio = GetComponent<AudioSource>();
        gm.GetComponent<GameMaster>().EnemiesAlive++;
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

	void OnCollisionEnter2D (Collision2D colInfo)
	{
        if (colInfo.relativeVelocity.magnitude > health)
        {
            Die();
        }

        if (colInfo.relativeVelocity.magnitude > 2)
        {
            //Debug.Log(hit.relativeVelocity.magnitude);
            spriteRenderer.sprite = damaged;
            Debug.Log("HURT!");
            health = health / 2f;
        }
       
	}

	public void Die ()
	{
        Debug.Log("Dead");

        gm.GetComponent<GameMaster>().score += 100;

        int death_index = UnityEngine.Random.Range(0, death_noises.Length);
        death_noise = death_noises[death_index];
        gm.GetComponent<GameMaster>().PlayDeathSound(death_noise);

        Instantiate(deathEffect, transform.position, Quaternion.identity);
        gm.GetComponent<GameMaster>().EnemiesAlive--;
        if (gm.GetComponent<GameMaster>().EnemiesAlive <= 0)
        {
            Invoke("LoadNextLevel", 2.75f);

        }
        gameObject.SetActive(false);
	}


    public void LoadNextLevel()
    {

        Debug.Log("GAME SET!");
        SceneManager.LoadScene((SceneManager.GetActiveScene().buildIndex) + 1);

    }


    public void PlayFishNoises()
    {
        float delay = UnityEngine.Random.Range(5f, 17f);
        int index = UnityEngine.Random.Range(0, fish_noises.Length);
        fish_noise = fish_noises[index];
        audio.PlayOneShot(fish_noise);
        Invoke("PlayFishNoises", delay);
    }

}
