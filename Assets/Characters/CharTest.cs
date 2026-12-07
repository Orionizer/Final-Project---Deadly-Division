using UnityEngine;

[CreateAssetMenu(fileName = "CharTest", menuName = "Scriptable Objects/CharTest")]
public class CharTest : ScriptableObject
{
    [Header("basic attack")]
    [SerializeField] public float basicLifetime;
    [SerializeField] public Vector2 basicScale;
    [SerializeField] public Vector2 basicOffset;
    [SerializeField] public int basicHitSpeed;
    [SerializeField] public float basicHitAngle;
    [Header("up attack")]
    [SerializeField] public float upLifetime;
    [SerializeField] public Vector2 upScale;
    [SerializeField] public Vector2 upOffset;
    [SerializeField] public int upHitSpeed;
    [SerializeField] public float upHitAngle;
}
