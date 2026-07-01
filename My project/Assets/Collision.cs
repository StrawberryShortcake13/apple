using UnityEngine;

public class NewMonoBehaviorScript : MonoBehaviour
{
    private AudioSource playerAudio;
    public AudioClip jumpSound;
    public bool isOnGround = true;

    // 1. Declare the ground check variable


    void Start()
    {
        playerAudio = GetComponent<AudioSource>();   
    }

    void Update()
    {
        // 2. Check for jump input and ensure the player is grounded
       

   
    }
}

// 3. Detect when the player hits the ground to allow jumping again