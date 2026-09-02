using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public AudioClip bgmClip; // Inspector mein audio file assign karo
    private AudioSource audioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        // AudioSource component add karo
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = bgmClip;
        audioSource.loop = true; // BGM repeat hota rahega
        audioSource.volume = 0.5f; // Volume adjust karo (0 to 1)
        audioSource.Play(); // BGM start karo
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
