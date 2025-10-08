using UnityEngine;

public class GameEffects : MonoBehaviour
{
    public static GameEffects Instance; // Singleton đơn giản

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmIngame;
    [SerializeField] private AudioClip bgmMenu;
    [SerializeField] private AudioClip sfxWin;
    [SerializeField] private AudioClip sfxLose;
    [SerializeField] private AudioClip sfxExplore;

    // [Header("VFX Prefabs")]
    // [SerializeField] private GameObject vfxDeath;
    // [SerializeField] private GameObject vfxWin;
    // [SerializeField] private GameObject vfxLose;

    private AudioSource _audioSourceBgm;
    private AudioSource _audioSourceSfx;

    private void Awake()
    {
        // Đảm bảo Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 2 AudioSource: 1 cho BGM, 1 cho SFX
            _audioSourceBgm = gameObject.AddComponent<AudioSource>();
            _audioSourceBgm.loop = true;
            _audioSourceBgm.volume = 0.5f;

            _audioSourceSfx = gameObject.AddComponent<AudioSource>();
            _audioSourceSfx.loop = false;
            _audioSourceSfx.volume = 1f;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ==== AUDIO ====
    public void PlayBgmIngame()
    {
        if (_audioSourceBgm.clip != bgmIngame)
        {
            _audioSourceBgm.clip = bgmIngame;
            _audioSourceBgm.Play();
        }
        else if (!_audioSourceBgm.isPlaying)
        {
            _audioSourceBgm.Play();
        }
    }

    public void PlayBgmMenu()
    {
        if (_audioSourceBgm.clip != bgmMenu)
        {
            _audioSourceBgm.clip = bgmMenu;
            _audioSourceBgm.Play();
        }
        else if (!_audioSourceBgm.isPlaying)
        {
            _audioSourceBgm.Play();
        }
    }

    public void PlayWinSfx()
    {
        _audioSourceBgm.Stop();
        _audioSourceSfx.Stop();
        _audioSourceSfx.clip = sfxWin;
        _audioSourceSfx.Play();
    }

    public void PlayLoseSfx()
    {
        _audioSourceBgm.Stop();
        _audioSourceSfx.Stop();
        _audioSourceSfx.clip = sfxLose;
        _audioSourceSfx.Play();
    }
    public void PlayExplosionSfx() => _audioSourceSfx.PlayOneShot(sfxExplore);

    // // ==== VFX ====
    // public void SpawnDeathVfx(Vector3 pos) => Instantiate(vfxDeath, pos, Quaternion.identity);
    // public void SpawnWinVfx(Vector3 pos) => Instantiate(vfxWin, pos, Quaternion.identity);
    // public void SpawnLoseVfx(Vector3 pos) => Instantiate(vfxLose, pos, Quaternion.identity);
}