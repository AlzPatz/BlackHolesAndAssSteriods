using GameTest;

namespace GravityWell;

static class Program
{
    static void Main(string[] args)
    {
        var game = new GravityWell(soundFactory: () => new MiniAudioSoundBackend());
        YakHost.Run(game, spriteTest: args.Contains("--sprite-test"));
    }
}
