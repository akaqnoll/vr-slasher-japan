using UnityEngine;

public abstract class EnemyMovement : MonoBehaviour
{

    public abstract void MoveTo(Vector3 destination);

    public abstract void Stop();

    public abstract bool HasReachedDestination { get; }

    public virtual bool TryMoveTo(Vector3 destination)
    {
        MoveTo(destination);
        return true;
    }
}
