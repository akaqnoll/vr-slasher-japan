using UnityEngine;

public class LevelFinishObjective : MonoBehaviour
{
    [Header("Second Spawner")]
    [SerializeField] private GameObject secondSpawnerVisual;
    [SerializeField] private Collider secondSpawnerCollider;
    [SerializeField] private Rigidbody secondSpawnerRigidbody;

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
        Debug.Log("Level finished!", this);
    }
}