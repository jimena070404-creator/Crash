using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "BossDsta", menuName = "Scriptable Objects/BossDsta")]
public class BossDsta : ScriptableObject
{
    public GameObject attackParticles;
    public GameObject hitParticles;
    public GameObject deathParticles;
    public GameObject stunParticles;
    public float maxHealth;
    public float attackRange;
    public float damageRange;
    public float attackTime;
    public float stunTime;
    public float moveSpeed;
    public string appearSound;
    public string chaseSound;
    public string attackSound;
    public string damageSound;
    public string deathSound;
    public string stunSound;
    [SerializeField][Range(0f,1f)]
    private float stunProbability;
    public bool CanBeStunned
    {
        get {return Random.value <= stunProbability;}
    }
}
