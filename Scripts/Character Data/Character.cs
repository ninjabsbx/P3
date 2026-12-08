
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Character")]
public class Character : ScriptableObject
{
    public string characterName;

    [Header("Movement")]
    public int speed;

    [Header("Appearance")]
    public Material characterSkin;
}
