using UnityEngine;

[CreateAssetMenu(menuName = "Game/Player Setup")]
public class SOPlayerSetup : ScriptableObject
{
    public float speed = 5f;
    public float forceJump = 5f;
    public float gravityScale = 1f;
}