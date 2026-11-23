using System.Collections;
using UnityEngine;

public class Hoop : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private float cooldown = 1f;

    private bool canIncrement = true;

    private void OnTriggerEnter(Collider other)
    {
        if (canIncrement && other.CompareTag("Ball"))
        {
            gameManager.IncrementScore();
            canIncrement = false;
            StartCoroutine(IncrementCooldown());
        }
    }

    private IEnumerator IncrementCooldown()
    {
        yield return new WaitForSeconds(cooldown);
        canIncrement = true;
    }
}
