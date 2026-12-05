using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance { get; private set;}
    private void Awake() 
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Playsfx(AudioClip sfxClip,Vector3 point)
    {
        AudioSource.PlayClipAtPoint(clip:sfxClip,position:point);
    }
}
