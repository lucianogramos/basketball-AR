using Oculus.Interaction;
using System.Collections;
using UnityEngine;

public class Basketball : MonoBehaviour
{
    [Tooltip("Multiplicador da velocidade ao soltar o objeto (ex: 1.5 = 50% mais forte)")]
    [SerializeField]
    private float forceFactor = 1.8f;

    private Rigidbody rb;
    private Grabbable grabbable;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();
    }

    void OnEnable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised += OnInteract;
    }

    void OnDisable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised -= OnInteract;
    }

    private void OnInteract(PointerEvent evt)
    {
        // Quando o jogador solta o objeto (Unselect), multiplica a velocidade calculada pela Meta
        if (evt.Type == PointerEventType.Unselect && rb != null)
        {
            StartCoroutine(applyForce());
        }
    }

    private IEnumerator applyForce()
    {
        yield return new WaitForFixedUpdate();
        rb.linearVelocity *= forceFactor;
    }
}
