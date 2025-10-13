using UnityEngine;
using JGD.Core;

namespace JGD.Audio
{
    /// <summary>
    /// 音频管理器，通过事件驱动来播放背景音乐和音效。
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Tooltip("用于播放背景音乐的音频源")]
        private AudioSource _musicSource;
        [Tooltip("用于播放音效的音频源")]
        private AudioSource _sfxSource;

        private void Awake()
        {
            // 在同一个GameObject上动态添加两个AudioSource组件
            _musicSource = gameObject.AddComponent<AudioSource>();
            _sfxSource = gameObject.AddComponent<AudioSource>();

            // 订阅播放事件
            EventManager.Instance.Subscribe("PlaySound", PlaySound);
            EventManager.Instance.Subscribe("PlayMusic", PlayMusic);
        }

        private void OnDestroy()
        {
            // 在对象销毁时取消订阅，防止内存泄漏
            if (EventManager.Instance != null)
            {
                EventManager.Instance.Unsubscribe("PlaySound", PlaySound);
                EventManager.Instance.Unsubscribe("PlayMusic", PlayMusic);
            }
        }

        /// <summary>
        /// 播放音效的回调方法。
        /// </summary>
        /// <param name="data">传递过来的数据，应为一个 AudioClip。</param>
        private void PlaySound(object data)
        {
            if (data is AudioClip clip)
            {
                // 使用 PlayOneShot 可以在不打断当前音效的情况下播放新的音效
                _sfxSource.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// 播放背景音乐的回调方法。
        /// </summary>
        /// <param name="data">传递过来的数据，应为一个 AudioClip。</param>
        private void PlayMusic(object data)
        {
            if (data is AudioClip clip)
            {
                _musicSource.clip = clip;
                _musicSource.loop = true; // 背景音乐通常是循环的
                _musicSource.Play();
            }
        }
    }
}
