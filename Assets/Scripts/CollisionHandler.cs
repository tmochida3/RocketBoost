using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;


    AudioSource audioSource;
    bool isControllable = true; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        //RespondToDebugKeys();
    }

    //void RespondToDebugKeys()
    //{
    //    if (Keyboard.current.lKey.isPressed){
    //        LoadNextLevel();
    //    }
    //}

    private void OnCollisionEnter(Collision collision)
    {
        string tag = collision.gameObject.tag;

        if (!isControllable) { return; }

        switch (tag)
        {
            case "Friendly":
                Debug.Log("Collided with Friendly");
                break;
            case "Finish":
                StartSuccessSequence();
                
                break;
            default:
                StartCrashSequence();
                Debug.Log("Collided with something else");
                break;
        }
    }

    private void StartSuccessSequence()
    {
        // add sfx and particles
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successSFX);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    private void StartCrashSequence()
    {
        // add sfx and particles
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSFX);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }

    //void LoadNextLevel()
    //{
    //    int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
    //    if (nextScene == SceneManager.sceneCountInBuildSettings)
    //    {
    //        nextScene = 0;
    //    }
    //    SceneManager.LoadScene(nextScene);
    //}

}
