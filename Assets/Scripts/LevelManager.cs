using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    #region Singleton Pattern no.1
    private static LevelManager instance;

    public static LevelManager Instance
    {
        get
        {
            if (instance == null)
            {
                var go= new GameObject("Level Manager");
                instance = go.AddComponent<LevelManager>();
            }
            return instance;
        }
    }
    void Awake()
    {
        if (instance == null)
        {
            instance = this; //In case we have one in the scene, this should ensure correctly setting it.
        }
        else
        {
            Destroy(this);
        }
    }
    #endregion

    #region Checkpoint Management

    private SortedList<int, HashSet<Checkpoint>> Checkpoints= new SortedList<int, HashSet<Checkpoint>>();
    private SortedList<int, HashSet<Checkpoint>> CheckpointsNotPassed = new SortedList<int, HashSet<Checkpoint>>();
    private Checkpoint LastCompleteCheckpoint = null;//In case we do a stationary reset (Desirable)
    public int MaxCheckpointOrdPassed { get; private set; } = 0;
    public int CreatorCheckpointIndex = int.MinValue;
    public bool Finished { get; private set; } = false;
    /// <summary>
    /// Adds a checkpoint to the manager
    /// </summary>
    /// <param name="Checkpoint">GameObject containing the Checkpoint.</param>
    /// <param name="CheckpointNumber">If checkpoints are numbered, which checkpoint this would be.</param>
    /// <returns>True on successful add, False if unsuccessful</returns>
    public bool AddCheckpointToList(Checkpoint Checkpoint, int CheckpointNumber = -1)
    {
        if (CheckpointNumber == -1)
        {
            CheckpointNumber = CreatorCheckpointIndex;
            Checkpoint.RankInSequence = CreatorCheckpointIndex;
            CreatorCheckpointIndex++;
            if (CreatorCheckpointIndex >= -1)
            {
                Debug.Log("Congratulations, you've somehow placed enough checkpoints to break the game. HOW?");//Leave this in, it's both a fault code and a message to stop.
            }
        }
        try
        {
            bool success = true;
            if (CheckpointsNotPassed.ContainsKey(CheckpointNumber))
            {
                 success = success && CheckpointsNotPassed[CheckpointNumber].Add(Checkpoint);
            }
            else
            {
                CheckpointsNotPassed.Add(CheckpointNumber, new HashSet<Checkpoint> { Checkpoint });
            }
            if (Checkpoints.ContainsKey(CheckpointNumber))
            {
                success = success && Checkpoints[CheckpointNumber].Add(Checkpoint);
            }
            else
            {
                Checkpoints.Add(CheckpointNumber, new HashSet<Checkpoint>() { Checkpoint });
            }
            return success;
        }
        catch {  return false; }
    }
    /// <summary>
    /// Removes first instance of a given GameObject from both the Checkpoint lists.
    /// </summary>
    /// <param name="Checkpoint">GameObject to search for</param>
    /// <returns>True on successful removal, False if Checkpoint was not present in the immutable list.</returns>
    public bool RemoveCheckpointFromList(Checkpoint Checkpoint)
    { 
        for(int i = 0; i<CheckpointsNotPassed.Count; i++)
        {
            var list = CheckpointsNotPassed[CheckpointsNotPassed.Keys[i]];
            if (list.Contains(Checkpoint)){
                list.Remove(Checkpoint);
                if (list.Count == 0)
                {
                    CheckpointsNotPassed.Remove(CheckpointsNotPassed.Keys[i]);
                    break;//Break is needed since we're now modifying the same list we're iterating over.
                }
            }
        }
        bool found= false;
        for (int i = 0; i < Checkpoints.Count; i++)
        {
            var list = Checkpoints[Checkpoints.Keys[i]];
            if (list.Contains(Checkpoint))
            {
                found = true;
                list.Remove(Checkpoint);
                if (list.Count == 0)
                {
                    Checkpoints.Remove(Checkpoints.Keys[i]);
                    break;
                }
            }
        }

        return found;
    }
    /// <summary>
    /// Repeatedly tries to remove any instances of Checkpoint from the list, even at a high cost
    /// </summary>
    /// <param name="Checkpoint">Checkpoint to purge</param>
    /// <returns></returns>
    public void PurgeFromList(Checkpoint Checkpoint)
    {
        bool found= true;
        while (found)
        {
            found = RemoveCheckpointFromList(Checkpoint);
        }
    }

    /// <summary>
    /// Sets a checkpoint set complete by the checkpoint reference
    /// </summary>
    /// <param name="Checkpoint"></param>
    /// <returns>True if successful, False otherwise.</returns>
    /// <remarks>Will break if you somehow have the same checkpoint multiple times, so fix that if you add the functionality.</remarks>
    public bool SetCheckpointLevelComplete(Checkpoint C)
    {
        if (CheckpointsNotPassed.Keys.Contains(C.RankInSequence))
        {
            var set = CheckpointsNotPassed[C.RankInSequence];
            if (set.Contains(C))
            {
                foreach (var item in set)
                {
                    item.SetPassed(true);
                }
                CheckpointsNotPassed.Remove(C.RankInSequence);
                MaxCheckpointOrdPassed = Mathf.Max(MaxCheckpointOrdPassed, C.RankInSequence);
                LastCompleteCheckpoint = C;

                CheckpointCompletion completion= new CheckpointCompletion(C.RankInSequence,Timer.GetShipTimer().GetTimeSinceStart());
                ReplayWriter.Instance.RecordNewCheckpointCompletion(completion);

                return true;
            }
        } 
        return false;
    }
    public int GetTotalCheckpoints()
    {
        return Checkpoints.Count;
    }
    public int GetTotalRemainingCheckpoints()
    {
        return CheckpointsNotPassed.Count;
    }
    /// <summary>
    /// Resets the total remaining checkpoints by deep-copying the total list of checkpoints into remaining checkpoints.
    /// </summary>
    public void NewLapReset()
    {
        CheckpointsNotPassed= new SortedList<int, HashSet<Checkpoint>>();
        foreach(KeyValuePair<int, HashSet<Checkpoint>> pair in Checkpoints)
        {
            CheckpointsNotPassed.Add(pair.Key, new HashSet<Checkpoint>());
            foreach(Checkpoint c in pair.Value)
            {
                CheckpointsNotPassed[pair.Key].Add(c);
                c.SetPassed(false);
            }
        }
        CheckpointCompletion completion = new CheckpointCompletion(-1, Timer.GetShipTimer().GetTimeSinceStart());
        ReplayWriter.Instance.RecordNewCheckpointCompletion(completion);
    }
    /// <summary>
    /// A function call which sets the "Finished" value in checkpoint manager if all prerequisits to finish a level have been completed (We have gone through all checkpoints.)
    /// </summary>
    /// <returns>True if succesfully finished, False if not</returns>
    public bool TryFinish()
    {
        if (GetTotalRemainingCheckpoints() == 0 && !Finished)
        {
            Finished = true;
            var timer=Timer.GetShipTimer();
            AudioManager.PlayFinishApplause();
            AudioManager.PlayCheckpointFlash();
            if(timer != null)
            {
                timer.PauseTimer();
            }
            //TODO: We do something here if we finish (Like timescale to zero, record our logs and time, etc.)
            ReplayWriter.Instance.Finish(timer.GetTimeSinceStart());
            return true;
        }
        return false;
    }

    #endregion


    #region Time Management
    public List<float> medalTimes= new List<float>() {0,0,0,0 };

    public void SetUpMedals()
    {
        //TODO for future, if we have a track system properly implemented: You'd get the medals algorithmically here, from the track file.
        //For now, we just set it directly for the level
        if (SceneManager.GetActiveScene().name == "LevelTestScene")
        {
            medalTimes = new List<float>() { 34.069f, 37, 40, 45 };
        }
        medalTimes.Sort();
    }

    public void GetAchievedMedalAndNextTime(float time, out string medal, out float nextTime)
    {
        if (medalTimes.Count != 4)
        {
            medal = "Error!";
            nextTime = 0;
            return;
        }

        if (time < medalTimes[0])
        {
            medal = "AUTHOR!!!";
            nextTime = 0;
            return;
        }
        if (time < medalTimes[1])
        {
            medal = "Gold!";
            nextTime = medalTimes[0];
            return;
        }
        if (time < medalTimes[2])
        {
            medal = "Silver";
            nextTime= medalTimes[1];
            return;
        }
        if(time < medalTimes[3])
        {
            medal = "Bronze";
            nextTime = medalTimes[2];
            return;
        }
        medal = "None :(";
        nextTime = medalTimes[3];
        return;
    }

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetUpMedals();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
