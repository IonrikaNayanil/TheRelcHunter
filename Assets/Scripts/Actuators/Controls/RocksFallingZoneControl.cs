
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RocksFallingZoneControl : MonoBehaviour
{
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private List<GameObject> rocks;
    [SerializeField] private float rocksPositionSpace;
    [SerializeField] private int rocksMaxNum;
    [SerializeField] private float rocksAppearDelay;
    [SerializeField] private Transform spawnCenterTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private RectTransform _rectTransform;
    private Rigidbody2D _rigidbody;
    private float leftBorderX;
    private float leftBorderY;
    private float fallingZoneLength;
    private bool rocksAppearDelayed;
    void Start()
    {
        Canvas.ForceUpdateCanvases();
        _rectTransform = GetComponent<RectTransform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        leftBorderX = spawnCenterTransform.position.x - 0.5f*_rectTransform.rect.width;
        leftBorderY = spawnCenterTransform.position.y;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        /*for (int i = 0; i < rocks.Count; i++)
        {
            if (rocks[i].active == false)
            {
                GameObject rockToDelete = rocks[i];
                rocks.RemoveAt(i);
                Destroy(rockToDelete);
            }
        }*/
        if (rocksAppearDelayed == false)
        {
            if (rocks.Count < rocksMaxNum)
            {
                float randomRockXPos = Random.Range(-_rectTransform.rect.width/2, _rectTransform.rect.width/2);
                bool isRockNear = false;
                foreach (GameObject rock in rocks)
                {
                    float xPosNextRock = rock.transform.position.x;
                    float xPosGenRock = randomRockXPos + spawnCenterTransform.position.x;
                    if (Mathf.Abs(xPosNextRock - xPosGenRock) < rocksPositionSpace)
                    {
                        isRockNear = true;
                        break;
                    }
                }
                if (isRockNear == false)
                {
                    Vector3 randomRockFullPos = new Vector3(randomRockXPos + spawnCenterTransform.position.x, leftBorderY - 0.8f, 0); // + spawnCenterTransform.position.x
                    GameObject rock = Instantiate(rockPrefab, randomRockFullPos, Quaternion.identity);
                    RockFallControl rockFallControl = rock.GetComponent<RockFallControl>();
                    rockFallControl.Initialize();
                    rockFallControl.fallingZoneControl = this;
                    AttachZoneToRock(rock, _rigidbody);
                    rocks.Add(rock);
                    rockFallControl.StartFalling();
                    StartCoroutine(RocksAppearDelay());
                }
            }
        }
    }

    private IEnumerator RocksAppearDelay()
    {
        rocksAppearDelayed = true;
        yield return new WaitForSeconds(rocksAppearDelay);
        rocksAppearDelayed = false;
    }

    public void AttachZoneToRock(GameObject rock, Rigidbody2D bodyToConnect)
    {

        FixedJoint2D joint = rock.AddComponent<FixedJoint2D>();

        joint.connectedBody = bodyToConnect;

        joint.enableCollision = false;

        joint.autoConfigureConnectedAnchor = false;

        joint.anchor = new Vector2(0f, 1f);

        //float connectedAnchorX = bodyToConnect.transform.position.x - rock.transform.position.x;
        //joint.connectedAnchor = new Vector2(connectedAnchorX, -0.7f);
        joint.autoConfigureConnectedAnchor = true;

        joint.breakForce = 200f;
        joint.breakTorque = 200f;

        joint.dampingRatio = 0.1f;

        joint.frequency = 0f;
    }

    public void DeleteRock(GameObject _rock)
    {
        foreach (GameObject rock in rocks)
        {
            if (_rock.Equals(rock))
            {
                //rock.SetActive(false);
                rocks.Remove(rock);
                Destroy(_rock);
                break;
            }
        }
    }
}
