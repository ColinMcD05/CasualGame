using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioMixerGroup mixer;

    public void Start()
    {
        Invoke("AssignMixers", .01f);
        print(gameObject.name);
    }

    public void AssignMixers()
    {
        AudioSource[] sources = GameObject.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

        foreach (AudioSource source in sources)
        {
            if (source.outputAudioMixerGroup != null)
                continue;

            source.outputAudioMixerGroup = mixer;
        }
    }
}
