using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class RockFallControl : MonoBehaviour
{
    [SerializeField] private float rockFinalMass;
    [SerializeField] private Color rockFinalColor;
    [SerializeField] private float fallingDelay;
    [SerializeField] public RocksFallingZoneControl fallingZoneControl;
    [SerializeField] private AnimationCurve fallingCurve;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private float rockMassStart;
    private Color rockColorStart;
    void Start()
    {

    }

    public void Initialize()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        rockMassStart = _rigidbody.mass;
        rockColorStart = _spriteRenderer.color;
    }

    public void StartFalling()
    {
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        StartCoroutine(FallRoutine(fallingDelay));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ProjectileTransparent") == false)
        {
            fallingZoneControl.DeleteRock(this.gameObject);
        }

    }

    private IEnumerator FallRoutine(float duration)
    {
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float newMass = Mathf.Lerp(rockMassStart, rockFinalMass, fallingCurve.Evaluate(time / duration));
            _rigidbody.mass = newMass;

            _rigidbody.WakeUp();

            FixedJoint joint = GetComponent<FixedJoint>();
            if (joint != null && joint.connectedBody != null)
            {
                joint.connectedBody.WakeUp();
            }
            _rigidbody.AddForce(Vector3.down * 0.001f, ForceMode2D.Impulse);



            float newColorR = Mathf.Lerp(rockColorStart.r, rockFinalColor.r, time / duration);
            float newColorG = Mathf.Lerp(rockColorStart.g, rockFinalColor.g, time / duration);
            float newColorB = Mathf.Lerp(rockColorStart.b, rockFinalColor.b, time / duration);
            float newColorA = Mathf.Lerp(rockColorStart.a, rockFinalColor.a, time / duration);
            _spriteRenderer.color = new Color(newColorR, newColorG, newColorB, newColorA);

            yield return null;
        }
        _rigidbody.mass = rockFinalMass;
        _spriteRenderer.color = rockFinalColor;

    }
}
