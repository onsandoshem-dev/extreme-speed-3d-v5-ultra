using UnityEngine;

// Runtime-generated Phase 3 effects: nitro flames, drift smoke and speed-reactive engine audio.
[RequireComponent(typeof(PlayerCarController))]
public class AdvancedRaceEffects : MonoBehaviour
{
    PlayerCarController car;
    ParticleSystem nitroParticles, driftSmoke;
    AudioSource engineAudio;
    float audioPhase;

    void Awake()
    {
        car = GetComponent<PlayerCarController>();
        nitroParticles = CreateParticles("Nitro Exhaust", new Vector3(0, .35f, -2.15f), new Color(0.1f, .65f, 1f), 38f, .45f, .18f);
        driftSmoke = CreateParticles("Drift Tyre Smoke", new Vector3(0, .2f, -1.35f), new Color(.72f, .75f, .78f), 24f, .9f, .45f);
        var sourceObject = new GameObject("Engine Audio");
        sourceObject.transform.SetParent(transform, false);
        engineAudio = sourceObject.AddComponent<AudioSource>();
        engineAudio.clip = CreateEngineLoop();
        engineAudio.loop = true;
        engineAudio.volume = .16f;
        engineAudio.spatialBlend = 0f;
        engineAudio.Play();
    }

    void Update()
    {
        if (!car) return;
        var nitro = nitroParticles.emission;
        nitro.enabled = car.NitroActive;
        var smoke = driftSmoke.emission;
        smoke.enabled = car.IsDrifting;
        float speed = Mathf.Clamp01(car.SpeedKmh / 220f);
        engineAudio.pitch = Mathf.Lerp(.72f, 1.65f, speed) * (car.NitroActive ? 1.18f : 1f);
        engineAudio.volume = .10f + speed * .13f;
    }

    ParticleSystem CreateParticles(string label, Vector3 localPosition, Color tint, float rate, float lifetime, float size)
    {
        var go = new GameObject(label);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPosition;
        if (label == "Nitro Exhaust") go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true; main.startLifetime = lifetime; main.startSpeed = 3f;
        main.startSize = size; main.startColor = tint; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.rateOverTime = rate; emission.enabled = false;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 18f; shape.radius = .22f;
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = tint;
        ps.Play();
        return ps;
    }

    AudioClip CreateEngineLoop()
    {
        const int rate = 22050, length = 2;
        int count = rate * length;
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / rate;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * 72f * t) * .55f +
                          Mathf.Sin(2f * Mathf.PI * 144f * t) * .22f +
                          Mathf.Sin(2f * Mathf.PI * 216f * t) * .10f) * .35f;
        }
        AudioClip clip = AudioClip.Create("Procedural Engine Loop", count, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
