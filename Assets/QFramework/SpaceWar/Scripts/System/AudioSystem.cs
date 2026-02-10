using UnityEngine;
using QFramework;
using System.Collections.Generic;

namespace QFramework.SpaceWar
{
    public interface IAudioSystem : ISystem
    {
        void PlaySound(string soundName, float volume = 1.0f);
        void PlayMusic(string musicName, bool loop = true, float volume = 0.5f);
        void StopMusic();
        void SetMasterVolume(float volume);
    }

    public class AudioSystem : AbstractSystem, IAudioSystem
    {
        // 专门播放背景音乐的 Source
        private AudioSource mMusicSource;
        // 缓存已经加载过的 AudioClip，避免重复从 Resources 加载
        private Dictionary<string, AudioClip> mAudioCache = new Dictionary<string, AudioClip>();

        // 存储当前的主音量
        private float mMasterVolume = 1.0f;

        protected override void OnInit()
        {
            // 创建一个持久化的 GameObject 来挂载 AudioSource
            GameObject audioRoot = new GameObject("AudioRoot");
            Object.DontDestroyOnLoad(audioRoot);

            mMusicSource = audioRoot.AddComponent<AudioSource>();
        }

        public void PlaySound(string soundName, float volume = 1.0f)
        {
            AudioClip clip = GetAudioClip(soundName);
            if (clip != null)
            {
                // PlayOneShot 适合叠加播放短音效（射击、爆炸）
                // 它不需要占用单独的 AudioSource 实例
                mMusicSource.PlayOneShot(clip, volume * mMasterVolume);
            }
        }

        public void PlayMusic(string musicName, bool loop = true, float volume = 0.5f)
        {
            AudioClip clip = GetAudioClip(musicName);
            if (clip != null)
            {
                if (mMusicSource.clip == clip && mMusicSource.isPlaying) return;

                mMusicSource.clip = clip;
                mMusicSource.loop = loop;
                mMusicSource.volume = volume * mMasterVolume;
                mMusicSource.Play();
            }
        }

        public void StopMusic()
        {
            mMusicSource.Stop();
        }

        public void SetMasterVolume(float volume)
        {
            mMasterVolume = Mathf.Clamp01(volume);
            mMusicSource.volume = mMasterVolume * 0.5f; // BGM 通常比音效小一点
        }

        /// <summary>
        /// 从 Resources/Audio 加载音频并缓存
        /// </summary>
        private AudioClip GetAudioClip(string name)
        {
            if (mAudioCache.TryGetValue(name, out var clip))
            {
                return clip;
            }

            // 假设你的音频文件放在 Assets/Resources/Audio/ 目录下
            clip = Resources.Load<AudioClip>($"Audio/{name}");
            if (clip != null)
            {
                mAudioCache.Add(name, clip);
            }
            else
            {
                Debug.LogWarning($"[AudioSystem] 找不到音效文件: Audio/{name}");
            }
            return clip;
        }
    }
}