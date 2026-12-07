using UnityEditor;
using UnityEngine;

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

    public bool muted=false;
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
        
    }
    /// <summary>
    /// Plays a specific Audio Source Clip in the Audio Source as One Shot
    /// </summary>
    public void PlayAudioOneShot(AudioSource AS)
    {
        if(!muted) AS.PlayOneShot(AS.clip);//This is a weird way to do it, but playing one-shots helps since it allows overlaps from the same source.
    }

    public static void PlayCheckpointFlash()
    {
        Instance.PlayCheckpointFlashInstance();
    }
    public void PlayCheckpointFlashInstance()
    {
        PlayAudioOneShot(checkpointFlash);
    }

    public static void PlayCountdownBeep()
    {
        Instance.PlayCountdownBeepInstance();
    }
    public void PlayCountdownBeepInstance()
    {
        PlayAudioOneShot(countdownBeep);
    }

    public static void PlayStartBeep()
    {
        Instance.PlayStartBeepInstance();
    }
    public void PlayStartBeepInstance()
    {
        PlayAudioOneShot(startBeep); //This is a very limiting implementation for a pitch-change beep since it affects playback rate, but that's fine for now.
    }

    public static void PlayButtonPositive()
    {
        Instance.PlayButtonPositiveInstance();
    }
    public void PlayButtonPositiveInstance()
    {
        PlayAudioOneShot(buttonPositive);
    }

    public static void PlayButtonNegative()
    {
        Instance.PlayButtonNegativeInstance();
    }
    public void PlayButtonNegativeInstance()
    {
        PlayAudioOneShot(buttonNegative);
    }

    public static void PlayFinishApplause()
    {
        Instance.PlayFinishApplauseInstance();
    }
    public void PlayFinishApplauseInstance()
    {
        PlayAudioOneShot(finishApplause);
    }
}
