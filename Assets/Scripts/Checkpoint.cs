using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public bool UseAutomaticRank = true; //Ignores the RankInSequence input field and assigns a value independently.
    [Min(1)]
    public int RankInSequence = 1;//What rank in sequence is this checkpoint? Checkpoints with the same rank are considered linked
    public int MinRankToOpen = 0;//Should this checkpoint be locked until we pass a checkpoint with a rank greater than specified?
    public float TimePassedInBestAttempt = -1;//TODO: Make Functional later: float for best time in replay we load at start once replay/logging system is functional
    public GameObject ChildTrigger; //Our child GameObject that serves as a trigger.

    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (UseAutomaticRank) LevelManager.Instance.AddCheckpointToList(this);
        else LevelManager.Instance.AddCheckpointToList(this, (int)RankInSequence);
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /// <summary>
    /// Helper to determine if we can currently complete the given checkpoint.
    /// </summary>
    /// <returns>True if checkpoint can be passed, False otherwise</returns>
    private bool CanPass()
    {
        return LevelManager.Instance.MaxCheckpointOrdPassed >= MinRankToOpen;
    }
    private bool TryPass()
    {
        if (CanPass())
        {
            audioSource.Play();
            return LevelManager.Instance.SetCheckpointLevelComplete(this);            
        }
        return false;
    }
    public void OnTriggerEnter(Collider other)
    {    
        if (other.attachedRigidbody.gameObject.layer==6)
        {
            bool passed=TryPass();
            //TODO: Once we set up a proper timing system, we would call for saving our time here.
        }
    }
    /// <summary>
    /// A callback for other scripts to set a checkpoint passed.
    /// </summary>
    /// <param name="passed">If True, will set Passed as Passed and deactivate pass trigger. If False, will set Passed as not passed and activate pass trigger.</param>
    public void SetPassed(bool passed)
    {
        ChildTrigger.SetActive(!passed);
    }
}
