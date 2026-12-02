
using UnityEngine;

public class JuiceVfxManager : MonoBehaviour
{
    public static JuiceVfxManager Instance
    {
        get;
        private set;
    }

    [Header("Particle Prefabs")]
    [SerializeField] private ParticleSystem coinFX;
    [SerializeField] private ParticleSystem jumpFX;
    [SerializeField] private ParticleSystem hitFX;
    [SerializeField] private ParticleSystem deathFX;
    [SerializeField] private ParticleSystem winFX;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }


    private void SpawnFX(
        ParticleSystem effect,
        Vector3 position)
    {
        if (!JuiceSwitch.Enabled || effect == null)
            return;

        Instantiate(
            effect,
            position,
            Quaternion.identity
        );
    }


    public void PlayCoin(Vector3 position)
    {
        SpawnFX(coinFX, position);
    }

    public void PlayJump(Vector3 position)
    {
        SpawnFX(jumpFX, position);
    }

    public void PlayHit(Vector3 position)
    {
        SpawnFX(hitFX, position);
    }

    public void PlayDeath(Vector3 position)
    {
        SpawnFX(deathFX, position);
    }

    public void PlayWin(Vector3 position)
    {
        SpawnFX(winFX, position);
    }
}
