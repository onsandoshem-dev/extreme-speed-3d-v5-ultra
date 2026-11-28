using UnityEngine;
using System.Collections;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance;
    public static bool RaceRequested;
    public float raceTime;
    public bool racing;
    public bool finished;
    public string status = "GARAGE";
    public int finishPosition = 1;
    public int careerReward;
    public bool isCareerRace;

    void Awake() { Instance = this; RaceRequested = false; isCareerRace = CareerRaceRequested; CareerRaceRequested = false; }

    public static bool CareerRaceRequested;

    public static void BeginRace()
    {
        if (Instance != null)
        {
            Instance.isCareerRace = CareerRaceRequested;
            CareerRaceRequested = false;
        }
        RaceRequested = true;
    }

    IEnumerator Start()
    {
        while (!RaceRequested) yield return null;
        status = "3"; yield return new WaitForSeconds(1);
        status = "2"; yield return new WaitForSeconds(1);
        status = "1"; yield return new WaitForSeconds(1);
        status = "GO!"; racing = true;
        yield return new WaitForSeconds(1); status = "";
    }

    void Update()
    {
        if (racing && !finished) raceTime += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Escape)) Time.timeScale = Time.timeScale > 0 ? 0 : 1;
    }

    public void Finish()
    {
        if (finished) return;
        finished=true; racing=false; status="FINISH!";
        finishPosition = 1;
        PlayerCarController player = FindObjectOfType<PlayerCarController>();
        if (player)
        {
            foreach (AIRacer ai in FindObjectsOfType<AIRacer>())
                if (ai.transform.position.z > player.transform.position.z) finishPosition++;
        }
        finishPosition = Mathf.Clamp(finishPosition, 1, 4);
        if (isCareerRace) careerReward = CareerProgression.RecordFinish(finishPosition);
        else careerReward = 1500 + Mathf.Max(0, 3000 - Mathf.RoundToInt(raceTime * 10));
        GarageData.Credits += careerReward;
        if (GlobalLeaderboard.Instance != null)
        {
            string carName = GarageData.Cars[Mathf.Clamp(GarageData.Selected, 0, GarageData.Cars.Length - 1)].name;
            GlobalLeaderboard.Instance.Submit(raceTime, finishPosition, carName);
        }
    }
}
