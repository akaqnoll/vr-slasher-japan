using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LevelExitTrigger : MonoBehaviour
{
    [SerializeField] private LevelCompleteMenu levelCompleteMenu;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.GetComponentInParent<Player>()) levelCompleteMenu.ShowResults();
    }
}