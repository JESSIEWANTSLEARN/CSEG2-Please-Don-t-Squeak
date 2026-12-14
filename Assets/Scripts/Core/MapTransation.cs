using Unity.Cinemachine;
using UnityEngine;

public class MapTransation : MonoBehaviour
{

    [SerializeField] private PolygonCollider2D mapBoundry;
    private CinemachineConfiner2D confiner;

    void Awake()
    {

        confiner = FindAnyObjectByType<CinemachineConfiner2D>();

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player") && confiner != null)
        {

            confiner.BoundingShape2D = mapBoundry;
            confiner.InvalidateBoundingShapeCache();

        }

    }
}
