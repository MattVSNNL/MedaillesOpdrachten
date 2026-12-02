using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SoundManager : MonoBehaviour
{

    [SerializeField, Min(1)] private int _initialPoolSize = 5;

    private readonly List<AudioSource> _sources = new();

    void Awake()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            CreateSource();
        }
    }

    public void Play(SoundEffect effect)
    {
        if (effect == null || effect.Clip == null) return;

        AudioSource source = GetAvailableSource();

        source.clip = effect.Clip;
        source.volume = effect.Volume;
        source.pitch = effect.GetPitch();

        source.Play();
    }

    private AudioSource GetAvailableSource()
    {
        foreach (AudioSource source in _sources)
        {
            if (!source.isPlaying)
                return source;
        }

        return CreateSource();
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;

        _sources.Add(source);

        return source;
    }
}
