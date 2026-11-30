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

    [SerializeField]
    private AudioClip[] sfx;

    private Rigidbody rb;
    private Grabbable grabbable;
    private AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();
        audioSource = GetComponent<AudioSource>();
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

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ring") || collision.gameObject.CompareTag("Floor"))
        {
            int index = Random.Range(0, sfx.Length);
            AudioClip currentAudioClip = sfx[index];
            audioSource.PlayOneShot(currentAudioClip);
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
