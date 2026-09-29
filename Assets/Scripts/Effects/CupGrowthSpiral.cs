using UnityEngine;

// A bounded, reusable pair of helical particle streams in the cup's local space.
public sealed class CupGrowthSpiral : MonoBehaviour
{
    [SerializeField] private ParticleSystem glow;
    [SerializeField] private ParticleSystem sparkles;
    [SerializeField] private float duration = 1.15f;
    [SerializeField] private float radius = 72f;
    [SerializeField] private float height = 205f;
    [SerializeField] private float turns = 1.65f;
    private readonly ParticleSystem.Particle[] particles = new ParticleSystem.Particle[160];
    private float elapsed;
    private bool running;
    public void PlayEffect()
    {
        elapsed = 0; running = true;
        glow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        glow.Play(false); glow.Pause(false);
        sparkles.Play(false); sparkles.Pause(false);
        Render(0);
    }
    private void Update()
    {
        if (!running) return;
        elapsed += Time.deltaTime;
        Render(elapsed / duration);
        if (elapsed >= duration + .45f) StopEffect();
    }
    private void Render(float progress)
    {
        int count = 0;
        for (int arm = 0; arm < 2; arm++)
        for (int i = 0; i < 70; i++)
        {
            float u = progress - i * .005f;
            if (u < 0 || u > 1) continue;
            float alpha = (1f - i / 70f) * Mathf.Clamp01((1.36f-progress)/.36f);
            particles[count++] = Make(u, arm, 9f, new Color(1f,.78f,.26f,alpha));
        }
        glow.SetParticles(particles, count);
        count = 0;
        for (int arm = 0; arm < 2; arm++)
        for (int i = 0; i < 10; i++)
        {
            float u = progress - i * .035f;
            if (u < 0 || u > 1) continue;
            float alpha = (1f-i/10f)*Mathf.Clamp01((1.36f-progress)/.36f);
            particles[count++] = Make(u,arm,12f+(i%3)*3f,new Color(1f,.94f,.65f,alpha));
        }
        sparkles.SetParticles(particles,count);
    }
    private ParticleSystem.Particle Make(float u,int arm,float size,Color color)
    {
        float angle = u * turns * Mathf.PI * 2f + arm * Mathf.PI;
        float r = radius * Mathf.Lerp(1f,.32f,u);
        return new ParticleSystem.Particle { position = new Vector3(Mathf.Cos(angle)*r,height*u,Mathf.Sin(angle)*r*.32f), startSize=size,startColor=color,startLifetime=10f,remainingLifetime=10f,randomSeed=(uint)(arm+1) };
    }
    private void StopEffect()
    {
        running=false;
        if(glow!=null)glow.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        if(sparkles!=null)sparkles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
    }
    private void OnDisable() { StopEffect(); }
}

