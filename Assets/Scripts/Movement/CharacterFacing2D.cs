using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[DisallowMultipleComponent]
public class CharacterFacing2D : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _threshold = 0.01f;

    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidBody;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        float horizontal = _rigidBody.linearVelocity.x;

        if (Mathf.Abs(horizontal) <= _threshold) return;

        _spriteRenderer.flipX = horizontal < 0f;
    }
}
