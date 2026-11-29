using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class AuraParticleSystem : MonoBehaviour
{
    [Header("Particle Settings")]
    public Element elementType = Element.Pyro;
    public Color particleColor = Color.red;
    public float emissionRate = 10f;
    public float particleSize = 0.5f;
    public float particleLifetime = 2f;
    public float particleSpeed = 1f;
    
    [Header("Animation")]
    public float colorIntensityMultiplier = 1.0f;
    public float sizeMultiplier = 1.0f;
    public float speedMultiplier = 1.0f;
    
    private ParticleSystem particleSystem;
    private ParticleSystem.MainModule mainModule;
    private ParticleSystem.EmissionModule emissionModule;
    private ParticleSystem.ColorOverLifetimeModule colorModule;
    private ParticleSystem.SizeOverLifetimeModule sizeModule;
    
    private Combatant combatant;
    private bool isActive = false;
    
    void Start()
    {
        // Get particle system components
        particleSystem = GetComponent<ParticleSystem>();
        mainModule = particleSystem.main;
        emissionModule = particleSystem.emission;
        colorModule = particleSystem.colorOverLifetime;
        sizeModule = particleSystem.sizeOverLifetime;
        
        // Configure initial particle settings
        ConfigureParticleSystem();
        
        // Get the combatant component
        combatant = GetComponentInParent<Combatant>();
        
        // Note: Since we can't subscribe to aura events, we'll check for auras in Update method
        
        // Initially disable the particle system
        particleSystem.Stop();
    }
    
    void Update()
    {
        // Update particle system based on active auras
        UpdateParticleSystem();
    }
    
    void ConfigureParticleSystem()
    {
        // Set particle color
        mainModule.startColor = particleColor;
        
        // Set particle size
        mainModule.startSize = particleSize * sizeMultiplier;
        
        // Set particle lifetime
        mainModule.startLifetime = particleLifetime;
        
        // Set particle speed
        mainModule.startSpeed = particleSpeed * speedMultiplier;
        
        // Configure emission rate
        emissionModule.rateOverTime = emissionRate;
        
        // Configure color over lifetime
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(particleColor * colorIntensityMultiplier, 0.0f),
                new GradientColorKey(particleColor * 0.5f, 1.0f) 
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.0f, 1.0f) 
            }
        );
        colorModule.color = gradient;
        
        // Configure size over lifetime
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0.0f, 1.0f);
        sizeCurve.AddKey(1.0f, 0.2f);
        sizeModule.size = new ParticleSystem.MinMaxCurve(1.0f, sizeCurve);
    }
    
    void UpdateParticleSystem()
    {
        if (combatant == null || combatant.auraController == null)
            return;
        
        // Check if there's an active aura of our element type
        bool shouldActivate = false;
        
        Aura currentAura = combatant.auraController.GetCurrentAura();
        if (currentAura != null && currentAura.IsActive() && currentAura.reactionElement == elementType)
        {
            shouldActivate = true;
        }
        
        // Activate or deactivate particle system based on aura presence
        if (shouldActivate && !isActive)
        {
            ActivateParticleSystem();
        }
        else if (!shouldActivate && isActive)
        {
            DeactivateParticleSystem();
        }
    }
    
    void ActivateParticleSystem()
    {
        if (particleSystem != null)
        {
            particleSystem.Play();
            isActive = true;
        }
    }
    
    void DeactivateParticleSystem()
    {
        if (particleSystem != null)
        {
            particleSystem.Stop();
            isActive = false;
        }
    }
    
    // Cleanup
    void OnDestroy()
    {
        // No event subscriptions to unsubscribe from
    }
    
    // Public methods for manual control
    public void SetElementType(Element element)
    {
        elementType = element;
        particleColor = GetColorForElement(element);
        ConfigureParticleSystem();
    }
    
    Color GetColorForElement(Element element)
    {
        switch (element)
        {
            case Element.Pyro:
                return Color.red;
            case Element.Hydro:
                return Color.blue;
            case Element.Electro:
                return Color.magenta;
            case Element.Anemo:
                return Color.cyan;
            case Element.Void:
                return Color.black;
            default:
                return Color.white;
        }
    }
}