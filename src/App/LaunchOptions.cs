namespace PubgVisuals.App;

public sealed class LaunchOptions
{
    public string OffsetsPath { get; set; } = "offsets.local.json";
    public string ConfigPath { get; set; } = "config/user.config.json";
    public bool AimAssistEnabled { get; set; }
    public bool Headless { get; set; }

    public static LaunchOptions Parse(string[] args)
    {
        var o = new LaunchOptions();
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--offsets" when i + 1 < args.Length:
                    o.OffsetsPath = args[++i]; break;
                case "--config" when i + 1 < args.Length:
                    o.ConfigPath = args[++i]; break;
                case "--aim":
                    o.AimAssistEnabled = true; break;
                case "--headless":
                    o.Headless = true; break;
            }
        }
        return o;
    }
}