using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LevelExitTrigger : MonoBehaviour
{
    [SerializeField] private PlayerScore playerScore;
    [SerializeField] private LevelCompleteMenu levelCompleteMenu;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>())
        {
            playerScore.CompleteLevel();
            levelCompleteMenu.ShowResults();
        }
    }
}