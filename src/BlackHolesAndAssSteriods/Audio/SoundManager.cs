namespace GameTest;

/// <summary>Loads the game's sounds by name and forwards to the active backend.</summary>
public sealed class SoundManager : IDisposable
{
    public static readonly string[] Names = { "IM", "BG", "fire2", "thrusters", "explosion", "exphitast" };

    /// <summary>Starting volumes: music at 1.0, effects at 0.25 (-12 dB). P5 tunes them.</summary>
    public const float MusicVolume = 1.0f;
    public const float EffectVolume = 0.25f;

    public ISoundBackend Backend { get; }

    private SoundManager(ISoundBackend backend)
    {
        Backend = backend;
    }

    public static bool IsMusic(string name) => name == "IM" || name == "BG";

    /// <summary>
    /// Creates the backend (falling back to <see cref="SilentSoundBackend"/> if it throws)
    /// and loads every sound from {baseDir}/assets/audio/{name}.wav.
    /// </summary>
    public static SoundManager Create(Func<ISoundBackend> factory, string baseDir)
    {
        ISoundBackend backend;
        try
        {
            backend = factory();
        }
        catch (Exception)
        {
            backend = new SilentSoundBackend();
        }

        var manager = new SoundManager(backend);
        foreach (var name in Names)
        {
            bool music = IsMusic(name);
            backend.Load(name, Path.Combine(baseDir, "assets", "audio", name + ".wav"), music, music ? MusicVolume : EffectVolume);
        }
        return manager;
    }

    public void Play(string name) => Backend.Play(name);
    public void Stop(string name) => Backend.Stop(name);
    public void SetVolume(string name, float volume) => Backend.SetVolume(name, volume);
    public void SetMasterVolume(float volume) => Backend.SetMasterVolume(volume);
    public void Update() => Backend.Update();
    public void Dispose() => Backend.Dispose();
}
