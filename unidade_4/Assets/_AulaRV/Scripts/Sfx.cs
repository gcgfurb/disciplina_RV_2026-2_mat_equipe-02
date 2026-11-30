using System.Collections.Generic;
using UnityEngine;

namespace AulaRV
{
    public static class Sfx
    {
        const int k_SampleRate = 44100;
        static readonly Dictionary<string, AudioClip> s_Cache = new Dictionary<string, AudioClip>();

        public static void Success(Vector3 pos) => Play("success", pos, 0.7f);
        public static void Click(Vector3 pos) => Play("click", pos, 0.8f);
        public static void Pop(Vector3 pos) => Play("pop", pos, 0.8f);
        public static void Hit(Vector3 pos) => Play("hit", pos, 0.8f);
        public static void Shoot(Vector3 pos) => Play("shoot", pos, 0.5f);
        public static void Error(Vector3 pos) => Play("error", pos, 0.6f);
        public static void Door(Vector3 pos) => Play("door", pos, 0.7f);

        static void Play(string id, Vector3 pos, float volume)
        {
            AudioSource.PlayClipAtPoint(Get(id), pos, volume);
        }

        static AudioClip Get(string id)
        {
            if (s_Cache.TryGetValue(id, out var clip))
                return clip;

            float[] data;
            switch (id)
            {
                case "success": data = Notes(new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.11f, 0.35f); break;
                case "click": data = Sweep(1400f, 900f, 0.05f, 0f); break;
                case "pop": data = Sweep(900f, 1800f, 0.09f, 0.1f); break;
                case "hit": data = Notes(new[] { 880f, 1318.5f }, 0.07f, 0.2f); break;
                case "shoot": data = Sweep(1600f, 300f, 0.15f, 0.25f); break;
                case "error": data = Notes(new[] { 220f, 174.6f }, 0.12f, 0.12f, true); break;
                default: data = Sweep(90f, 50f, 0.9f, 0.35f); break; // door
            }

            clip = AudioClip.Create(id, data.Length, 1, k_SampleRate, false);
            clip.SetData(data, 0);
            s_Cache[id] = clip;
            return clip;
        }

        // Sequência de notas (arpejo); "square" deixa o timbre mais áspero.
        static float[] Notes(float[] freqs, float noteLen, float tail, bool square = false)
        {
            int noteSamples = (int)(noteLen * k_SampleRate);
            int total = noteSamples * freqs.Length + (int)(tail * k_SampleRate);
            var data = new float[total];
            for (int n = 0; n < freqs.Length; n++)
            {
                int start = n * noteSamples;
                int len = n == freqs.Length - 1 ? total - start : noteSamples * 2;
                for (int i = 0; i < len && start + i < total; i++)
                {
                    float t = i / (float)k_SampleRate;
                    float env = Mathf.Exp(-t * 7f) * Mathf.Clamp01(i / 200f);
                    float s = Mathf.Sin(2f * Mathf.PI * freqs[n] * t);
                    if (square) s = Mathf.Sign(s) * 0.5f;
                    data[start + i] += s * env * 0.35f;
                }
            }
            return data;
        }

        // Varredura de frequência com um pouco de ruído opcional.
        static float[] Sweep(float from, float to, float length, float noise)
        {
            int total = (int)(length * k_SampleRate);
            var data = new float[total];
            float phase = 0f;
            var rng = new System.Random(s_Seed++);
            for (int i = 0; i < total; i++)
            {
                float k = i / (float)total;
                phase += 2f * Mathf.PI * Mathf.Lerp(from, to, k) / k_SampleRate;
                float env = (1f - k) * Mathf.Clamp01(i / 100f);
                float n = (float)(rng.NextDouble() * 2.0 - 1.0) * noise;
                data[i] = (Mathf.Sin(phase) * (1f - noise) + n) * env * 0.5f;
            }
            return data;
        }

        static int s_Seed = 1;
    }
}
