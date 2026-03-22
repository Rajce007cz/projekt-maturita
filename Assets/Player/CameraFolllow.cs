using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    // Pojistka, aby existovala vždy jen jedna kamera
    private static CameraFollow instance;

    void Awake()
    {
        // Pokud už nějaká kamera existuje a my jsme nová, zničíme se
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Jinak si řekneme, že my jsme ta hlavní kamera a přežijeme změnu scény!
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Pokud je kamera uvnitř hráče, tady raději vynutíme offset na Z = -10
        Vector3 targetOffset = new Vector3(offset.x, offset.y, -10f);

        Vector3 desiredPosition = target.position + targetOffset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}