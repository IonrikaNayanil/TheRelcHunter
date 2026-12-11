using System.Collections;
using UnityEngine;

public class HTorqGenerator : MonoBehaviour
{
    [SerializeField] private float torqueImpulse = 10f; // Сила импульса (отрицательная — по часовой стрелке)
    [SerializeField] private float torqueDelay = 3.0f;
    private Rigidbody2D rb;
    bool delayStarted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!delayStarted)
        {
            ApplySpinImpulse();
            torqueImpulse = -torqueImpulse;
            delayStarted = true;
            StartCoroutine(TorqPause());
        }
    }

    private IEnumerator TorqPause()
    {
        yield return new WaitForSeconds(torqueDelay);
        delayStarted = false;
    }

    // Вызывайте этот метод, когда нужно придать импульс
    public void ApplySpinImpulse()
    {
        rb.AddTorque(torqueImpulse, ForceMode2D.Impulse);
    }
}
