using Oculus.Interaction;
using System.Collections;
using UnityEngine;

public class Basketball : MonoBehaviour
{
    [Tooltip("Multiplicador da velocidade ao soltar o objeto (ex: 1.5 = 50% mais forte)")]
    [SerializeField]
    private float forceFactor = 1.8f;

    [SerializeField]
    private Vector3 startPosition = new(0, 0, 1.5f);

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
        {
            grabbable.WhenPointerEventRaised += WhenPointerEventRaised;
        }
    }

    void OnDisable()
    {
        if (grabbable != null)
        {
            grabbable.WhenPointerEventRaised -= WhenPointerEventRaised;
        }
    }

    private void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            ResetPosition();
        }
    }

    private void WhenPointerEventRaised(PointerEvent evt)
    {
        // Quando o jogador solta o objeto (Unselect), multiplica a velocidade calculada pela Meta
        if (evt.Type == PointerEventType.Unselect && rb != null)
        {
            StartCoroutine(ApplyForce());
        }
    }

    private IEnumerator ApplyForce()
    {
        yield return new WaitForFixedUpdate();
        rb.linearVelocity *= forceFactor;
    }

    private void ResetPosition()
    {
        transform.position = startPosition;
    }
}
