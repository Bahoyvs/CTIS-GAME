using UnityEngine;
using UnityEngine.Audio;

namespace CBuilding.Audio
{
    /// <summary>
    /// Single control point for the player's volume settings (0..1, linear), persisted in
    /// PlayerPrefs. UI (SettingsMenuUI) only reads/writes these properties; the values are
    /// pushed into the bound AudioMixer's exposed parameters (MusicAudioMixer:
    /// "MasterVolume" on Master, "MusicVolume" on Master/Music). MusicDirector binds the
    /// mixer from its output group in Start (SetFloat is ignored in Awake).
    /// New buses (e.g. SFX) = new group + exposed param in the mixer + one property here.
    /// </summary>
    public static class GameAudioSettings
    {
        public const string MasterParam = "MasterVolume";
        public const string MusicParam = "MusicVolume";

        private const string MasterKey = "cb_vol_master";
        private const string MusicKey = "cb_vol_music";

        private static AudioMixer s_mixer;

        public static float Master
        {
            get => PlayerPrefs.GetFloat(MasterKey, 1f);
            set => Set(MasterKey, MasterParam, value);
        }

        public static float Music
        {
            get => PlayerPrefs.GetFloat(MusicKey, 1f);
            set => Set(MusicKey, MusicParam, value);
        }

        /// <summary>Attach the mixer and apply the saved values to it.</summary>
        public static void Bind(AudioMixer mixer)
        {
            s_mixer = mixer;
            Apply(MasterParam, Master);
            Apply(MusicParam, Music);
        }

        private static void Set(string key, string param, float value)
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(key, value);
            Apply(param, value);
        }

        private static void Apply(string param, float linear)
        {
            if (s_mixer != null) s_mixer.SetFloat(param, LinearToDb(linear));
        }

        /// <summary>0..1 slider value → mixer dB (0 → -80 dB = silent).</summary>
        public static float LinearToDb(float linear) =>
            linear <= 0.0001f ? -80f : 20f * Mathf.Log10(linear);
    }
}
