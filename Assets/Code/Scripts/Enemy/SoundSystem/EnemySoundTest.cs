using UnityEngine;

public class EnemySoundTest : MonoBehaviour
{
    private void Start()
    {
        GetComponent<EnemySoundEmitter>().EmitSpecial();
         GetComponent<EnemySoundEmitter>().EmitSpecial();
    }
}