using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Primary class for handling any disembodied music. Functions as a fusion of Singleton/Static class so it persists between scenes.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public AudioSource checkpointFlash;
    public AudioSource countdownBeep;
    public AudioSource startBeep;
    public AudioSource finishApplause;
    public AudioSource buttonPositive;
    public AudioSource buttonNegative;

    public List<AudioClip> musicClips;
    public AudioSource musicSource;
    public bool randomizeMusic=true;//If not, we loop over them
    private int curClip = -1;
    public float musicVolume = 0.25f;
    public bool mutedSFX=false;
    public bool mutedMusic = false;
    #region Singleton Pattern no.3
    private static AudioManager instance=null;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AudioManager.prefab");
                instance=Instantiate(go, Vector3.zero, Quaternion.identity).GetComponent<AudioManager>();//Instantiate the GO in world-space and grab its AudioManager
            }
            return instance;
        }
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this; //In case we accidentally have one in the scene, this should ensure correctly setting it.
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);//Self-collect
        }
    }
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (mutedMusic)
        {
            musicSource.Stop();
        }
        else
        {
            musicSource.volume = musicVolume;
            if (!musicSource.isPlaying)
            {
                SwapMusicPlaying();
            }
        }
    }
    /// <summary>
    /// Swaps music to next in line based on settings in the manager and plays it.
    /// </summary>
    public void SwapMusicPlaying()
    {
        if (musicClips.Count == 0)
        {
            Debug.Log("No music clips, not playing.");
            return;
        }
        if(musicClips.Count == 1)
        {
            Debug.Log("Only one music clip, looping.");
            musicSource.Play();
        }

        int nextClip = curClip;
        if (randomizeMusic)
        {
            if (curClip == -1)
            {
                nextClip = Random.Range(0, musicClips.Count);
            }
            else
            {
                nextClip = Random.Range(0, musicClips.Count - 1);
                if (nextClip >= curClip)
                {
                    nextClip++; //Offset to exclude cur clip.
                }
            }
        }
        else
        {
            nextClip= (nextClip+1)%musicClips.Count;
        }
        musicSource.clip=musicClips[nextClip];
        curClip = nextClip;
        musicSource.Play();
    }
    /// <summary>
    /// Plays a specific Audio Source Clip in the Audio Source as One Shot
    /// </summary>
    public void PlaySFXOneShot(AudioSource AS)
    {
        if(!mutedSFX) AS.PlayOneShot(AS.clip);//This is a weird way to do it, but playing one-shots helps since it allows overlaps from the same source.
    }

    public static void PlayCheckpointFlash()
    {
        Instance.PlayCheckpointFlashInstance();
    }
    public void PlayCheckpointFlashInstance()
    {
        PlaySFXOneShot(checkpointFlash);
    }

    public static void PlayCountdownBeep()
    {
        Instance.PlayCountdownBeepInstance();
    }
    public void PlayCountdownBeepInstance()
    {
        PlaySFXOneShot(countdownBeep);
    }

    public static void PlayStartBeep()
    {
        Instance.PlayStartBeepInstance();
    }
    public void PlayStartBeepInstance()
    {
        PlaySFXOneShot(startBeep); //This is a very limiting implementation for a pitch-change beep since it affects playback rate, but that's fine for now.
    }

    public static void PlayButtonPositive()
    {
        Instance.PlayButtonPositiveInstance();
    }
    public void PlayButtonPositiveInstance()
    {
        PlaySFXOneShot(buttonPositive);
    }

    public static void PlayButtonNegative()
    {
        Instance.PlayButtonNegativeInstance();
    }
    public void PlayButtonNegativeInstance()
    {
        PlaySFXOneShot(buttonNegative);
    }

    public static void PlayFinishApplause()
    {
        Instance.PlayFinishApplauseInstance();
    }
    public void PlayFinishApplauseInstance()
    {
        PlaySFXOneShot(finishApplause);
    }
}
