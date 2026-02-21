using UnityEngine;

public class SoundManager : MonoBehaviour
{    
    public AudioClip flap;
    public AudioClip smash;
    private AudioSource audios;
    public void initAudio(AudioSource aa)
    {
        audios = aa;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlaySound(AudioClip clip, float values = 1f, bool destroyed = false, float p1=0.05f, float p2 = 1.2f)
    {
        audios.pitch = Random.Range(p1, p2);
        audios.PlayOneShot(clip, values);
    }
}
