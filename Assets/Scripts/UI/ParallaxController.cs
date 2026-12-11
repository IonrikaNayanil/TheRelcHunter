using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    [SerializeField] private Transform[] layers;
    [SerializeField] private float[] coeff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private int LayersCount;
    void Start()
    {
        LayersCount = layers.Length;
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < LayersCount; i++)
        {
            layers[i].position = transform.position*coeff[i];
        }
    }
}
