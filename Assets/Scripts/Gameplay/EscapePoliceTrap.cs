using UnityEngine;

/// <summary>Police-deployed trap that immobilizes the kart for 30 seconds.</summary>
[RequireComponent(typeof(SphereCollider))]
public sealed class EscapePoliceTrap : MonoBehaviour
{
    private const float StunSeconds = 30f;
    private EscapePoliceStationGenerator station;
    private float expiresAt;
    private bool remoteVisual;

    public int NetworkId { get; private set; }
    public bool IsRemoteVisual => remoteVisual;

    public void Initialize(EscapePoliceStationGenerator owner, float lifetime, int networkId)
    {
        station = owner;
        NetworkId = networkId;
        expiresAt = Time.time + lifetime;
        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.15f;
        Rigidbody body = GetComponent<Rigidbody>();
        if (body == null) body = gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    public void InitializeRemote(int networkId, Vector3 position)
    {
        NetworkId = networkId;
        remoteVisual = true;
        expiresAt = float.PositiveInfinity;
        transform.position = position;
        SphereCollider trigger = GetComponent<SphereCollider>();
        if (trigger != null) trigger.enabled = false;
    }

    public void SetRemotePosition(Vector3 position)
    {
        if (remoteVisual) transform.position = position;
    }

    private void Update()
    {
        if (!remoteVisual && Time.time >= expiresAt) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (remoteVisual) return;
        KartIHC.Kart.KartController kart = other.GetComponentInParent<KartIHC.Kart.KartController>();
        if (kart == null) return;
        // The host copy applies the effect; non-host copies are visual predictions.
        if (station != null && !station.IsAuthoritative) return;
        if (!kart.IsShielded)
        {
            kart.ApplyPoliceTrapEffect(StunSeconds);
            station?.NotifyKartTrapped(StunSeconds);
        }
        else
        {
            station?.PublishMessage("El escudo bloqueó una trampa policial.");
        }
        Destroy(gameObject);
    }
}
