
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(XRGrabInteractable))]
public class BolaBasqueteVR : MonoBehaviour
{
    [Header("Configuracao do arremesso")]
    [SerializeField] private float forcaArremesso = 1.15f;

    [Header("Reiniciar bola")]
    [SerializeField] private float alturaMinima = -2f;

    private Rigidbody rb;
    private XRGrabInteractable grab;

    private Vector3 posicaoInicial;
    private Quaternion rotacaoInicial;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();

        posicaoInicial = transform.position;
        rotacaoInicial = transform.rotation;

        // Configuracoes de fisica
        rb.mass = 0.62f;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        // Configuracoes do arremesso VR
        grab.throwOnDetach = true;
        grab.throwVelocityScale = forcaArremesso;
        grab.throwAngularVelocityScale = 1f;
        grab.forceGravityOnDetach = true;
    }

   

    public void ReiniciarBola()
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif

        rb.angularVelocity = Vector3.zero;

        rb.position = posicaoInicial;
        rb.rotation = rotacaoInicial;
    }
}
