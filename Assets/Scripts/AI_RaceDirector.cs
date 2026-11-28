using UnityEngine;

/// <summary>Race-wide difficulty and lightweight opponent coordination.</summary>
public class AI_RaceDirector : MonoBehaviour
{
    public static AI_RaceDirector Instance { get; private set; }
    [Range(0.7f, 1.35f)] public float difficulty = 1f;
    public float laneHalfWidth = 7.5f;
    void Awake() { Instance = this; }
    public float SpeedMultiplier(int racerIndex)
    {
        float progress = 0f;
        PlayerCarController player = FindObjectOfType<PlayerCarController>();
        if (player) progress = Mathf.Clamp01((player.transform.position.z + 8f) / 283f);
        // Gentle catch-up keeps the pack competitive without teleporting opponents.
        float catchup = Mathf.Lerp(1.05f, 0.94f, progress);
        return difficulty * catchup * (1f + racerIndex * .025f);
    }
    public float ChooseLane(AIRacer self, float currentLane)
    {
        float[] lanes = { -4.8f, 0f, 4.8f };
        float best = currentLane, bestCost = float.MaxValue;
        foreach (float lane in lanes)
        {
            float cost = Mathf.Abs(lane - currentLane) * .25f;
            foreach (AIRacer other in FindObjectsOfType<AIRacer>())
            {
                if (other == self) continue;
                Vector3 delta = other.transform.position - self.transform.position;
                if (delta.z > -3f && delta.z < 13f && Mathf.Abs(delta.x - (lane-currentLane)) < 2.8f)
                    cost += Mathf.Lerp(30f, 0f, Mathf.Clamp01(Mathf.Abs(delta.z) / 13f));
            }
            if (cost < bestCost) { bestCost = cost; best = lane; }
        }
        return Mathf.Clamp(best, -laneHalfWidth, laneHalfWidth);
    }
}
