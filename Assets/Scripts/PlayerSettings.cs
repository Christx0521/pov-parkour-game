using UnityEngine;

[CreateAssetMenu(fileName = "NewPlayerSettings", menuName = "Player/Settings")]
public class PlayerSettings : ScriptableObject
{
    public float WalkSpeed = 70f;
    public float SprintSpeed = 150f;
    public float JumpSpeed = 40f;
    public float RotateSpeed = 1f;
    
}

