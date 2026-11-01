using System.Collections;
using UnityEngine;

public class LevelFinishObjective : MonoBehaviour
{
    [Header("Second Spawner")]
    [SerializeField] private GameObject secondSpawnerVisual;
    [SerializeField] private Collider secondSpawnerCollider;
    [SerializeField] private Rigidbody secondSpawnerRigidbody;
    [Header("Stone Pillars")]
    [SerializeField] private Transform firstStonePillar;
    [SerializeField] private Transform secondStonePillar;
    [SerializeField, Min(0.01f)] private float pillarRiseSpeed = 2f;

    private int completedSpawnerCount;

    private void Awake()
    {
        secondSpawnerVisual.SetActive(false);
        secondSpawnerCollider.enabled = false;
        if (secondSpawnerRigidbody != null) secondSpawnerRigidbody.detectCollisions = false;
    }

    public void HandleSpawnerCompleted()
    {
        completedSpawnerCount++;

        if (completedSpawnerCount == 1)
        {
            secondSpawnerVisual.SetActive(true);
            secondSpawnerCollider.enabled = true;

            if (secondSpawnerRigidbody != null) secondSpawnerRigidbody.detectCollisions = true;

            Debug.Log("Second spawner activated!", this);
            return;
        }

        if (completedSpawnerCount == 2) AAA();
    }

    private void AAA()
    {
        StartCoroutine(RaisePillarsSequentially());
    }

    private IEnumerator RaisePillarsSequentially()
    {
        yield return RaisePillar(firstStonePillar);
        yield return RaisePillar(secondStonePillar);
    }

    private IEnumerator RaisePillar(Transform pillar)
    {
        if (pillar == null)
        {
            Debug.LogError("Stone pillar is not assigned!", this);
            yield break;
        }

        Vector3 targetPosition = new Vector3(pillar.position.x, 0f, pillar.position.z);

        while (Vector3.Distance(pillar.position, targetPosition) > 0.001f)
        {
            pillar.position = Vector3.MoveTowards(pillar.position, targetPosition, pillarRiseSpeed * Time.deltaTime);
            yield return null;
        }

        pillar.position = targetPosition;
    }
}