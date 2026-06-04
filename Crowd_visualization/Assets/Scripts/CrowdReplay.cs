using System.Collections.Generic;
using UnityEngine;

// Attach this script to an empty GameObject called "CrowdManager"
public class CrowdReplay : MonoBehaviour
{
    [Header("CSV files from Resources")]
    public TextAsset groundPointsCsv;   // ground_points.csv
    public TextAsset frameRiskCsv;      // frame_risk.csv

    [Header("Person prefab")]
    public GameObject personPrefab;     // Capsule prefab

    [Header("Playback settings")]
    public float framesPerSecond = 25f; // Same as your video FPS
    public bool loop = true;

    // Internal data structures
    class PersonState
    {
        public int personId;
        public float gx;
        public float gy;
    }

    Dictionary<int, List<PersonState>> frameToPersons
        = new Dictionary<int, List<PersonState>>();

    Dictionary<int, string> frameToRisk
        = new Dictionary<int, string>();

    Dictionary<int, GameObject> idToAgent
        = new Dictionary<int, GameObject>();

    float startTime;
    int maxFrame = 0;

    void Awake()
    {
        if (groundPointsCsv == null)
        {
            UnityEngine.Debug.LogError("Ground points CSV not assigned.");
            return;
        }

        ParseGroundPoints(groundPointsCsv.text);
        if (frameRiskCsv != null)
        {
            ParseFrameRisk(frameRiskCsv.text);
        }
    }

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        if (frameToPersons.Count == 0) return;

        float elapsed = Time.time - startTime;
        int currentFrame = Mathf.FloorToInt(elapsed * framesPerSecond);

        if (currentFrame > maxFrame)
        {
            if (loop)
            {
                startTime = Time.time; // restart
                currentFrame = 0;
            }
            else
            {
                return;
            }
        }

        UpdateAgentsForFrame(currentFrame);
    }

    void ParseGroundPoints(string csv)
    {
        // Expected header: frame_id,person_id,gx,gy
        string[] lines = csv.Split('\n');

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(',');

            if (cols.Length < 4) continue;

            int frameId = int.Parse(cols[0]);
            int personId = int.Parse(cols[1]);
            float gx = float.Parse(cols[2]);
            float gy = float.Parse(cols[3]);

            if (!frameToPersons.ContainsKey(frameId))
            {
                frameToPersons[frameId] = new List<PersonState>();
            }

            frameToPersons[frameId].Add(new PersonState
            {
                personId = personId,
                gx = gx,
                gy = gy
            });

            if (frameId > maxFrame) maxFrame = frameId;
        }

        UnityEngine.Debug.Log("Loaded ground points for " + frameToPersons.Count + " frames, maxFrame=" + maxFrame);
    }

    void ParseFrameRisk(string csv)
    {
        // Expected header: frame_id,density,risk
        string[] lines = csv.Split('\n');

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(',');

            if (cols.Length < 3) continue;

            int frameId = int.Parse(cols[0]);
            string risk = cols[2].Trim(); // "LOW" / "MEDIUM" / "HIGH"

            frameToRisk[frameId] = risk;
        }

        UnityEngine.Debug.Log("Loaded frame risk for " + frameToRisk.Count + " frames");
    }

    void UpdateAgentsForFrame(int frameId)
    {
        if (!frameToPersons.ContainsKey(frameId)) return;

        List<PersonState> persons = frameToPersons[frameId];

        // Determine color for this frame
        Color frameColor = Color.green;
        if (frameToRisk.ContainsKey(frameId))
        {
            frameColor = RiskToColor(frameToRisk[frameId]);
        }

        foreach (PersonState state in persons)
        {
            GameObject agent;

            if (!idToAgent.TryGetValue(state.personId, out agent))
            {
                agent = Instantiate(personPrefab, Vector3.zero, Quaternion.identity);
                agent.name = "Person_" + state.personId;
                idToAgent[state.personId] = agent;
            }

            // Map gx->x, gy->z, y=0 on plane
            agent.transform.position = new Vector3(state.gx, 0f, state.gy);

            // Color by frame risk
            Renderer r = agent.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = frameColor;
            }
        }
    }

    Color RiskToColor(string risk)
    {
        risk = risk.ToUpperInvariant();
        switch (risk)
        {
            case "HIGH": return Color.red;
            case "MEDIUM": return Color.yellow;
            case "LOW": return Color.green;
            default: return Color.white;
        }
    }
}
