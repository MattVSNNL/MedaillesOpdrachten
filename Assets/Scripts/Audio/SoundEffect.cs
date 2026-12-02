using UnityEngine;

[CreateAssetMenu(fileName = "SoundEffect", menuName = "Audio/Sound Effect")]
public class SoundEffect : ScriptableObject
{
    public AudioClip Clip => _clip;
    public float Volume => _volume;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _clip;


    [SerializeField, Range(0f, 10f)]
    private float _volume = 1f;

    [Header("Pitch Settings")]

    [SerializeField, Range(0.1f, 3f)] private float _minPitch = 1f;
    [SerializeField, Range(0.1f, 3f)] private float _maxPitch = 1f;

    public float GetPitch()
    {
        return Random.Range(Mathf.Min(_minPitch, _maxPitch), Mathf.Max(_minPitch, _maxPitch));
    }
}
