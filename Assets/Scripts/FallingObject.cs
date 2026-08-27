using UnityEngine;

namespace Workshop
{
    public enum ObjectType
    {
        Iyi,
        Bomba,
        Nadir
    }

    [RequireComponent(typeof(Rigidbody))]
    public class FallingObject : MonoBehaviour
    {
        [Header("Dusme")]
        [Tooltip("Dusme hizi")]
        [SerializeField] private float fallSpeed = 2.5f;

        [Tooltip("Carpismada savrulma limiti")]
        [SerializeField] private float maxPushSpeed = 3f;

        [Tooltip("Sepet icindeyken savrulma limiti")]
        [SerializeField] private float basketPushSpeed = 1.5f;

        [Tooltip("Sepete tutunma gucu")]
        [SerializeField] private float basketPull = 5f;

        [Header("Obje")]
        [Tooltip("Iyi puan verir, Bomba can goturur, Nadir buyuk puan")]
        [SerializeField] private ObjectType objectType = ObjectType.Iyi;

        [Tooltip("Verecegi puan")]
        [SerializeField] private int scoreValue = 10;

        private const float AltSinirY = -5f;

        private Transform _transform;
        private Rigidbody _govde;
        private ObjectPool _havuz;
        private bool _sayildi;
        private float _hedefHiz;
        private Transform _sepet;

        private void Awake()
        {
            _transform = transform;
            _govde = GetComponent<Rigidbody>();
            _hedefHiz = fallSpeed;
        }

        // Spawn'da sifirlama
        public void SpawnHazirla(ObjectPool havuz)
        {
            _havuz = havuz;
            _sayildi = false;
            _sepet = null;

            _hedefHiz = fallSpeed;
            GameManager oyun = GameManager.Instance;
            if (oyun != null)
            {
                _hedefHiz = Mathf.Min(fallSpeed * oyun.FallSpeedMultiplier, oyun.MaxFallSpeed);
            }

            _govde.linearVelocity = new Vector3(0f, -_hedefHiz, 0f);
            _govde.angularVelocity = Vector3.zero;
            _govde.linearDamping = 1f;
            _govde.angularDamping = 3f;
        }

        private void FixedUpdate()
        {
            // Sepete tutunma
            if (_sayildi && _sepet != null)
            {
                float fark = _sepet.position.x - _transform.position.x;
                _govde.AddForce(new Vector3(fark * basketPull, 0f, 0f), ForceMode.Acceleration);
            }

            // Hiz limitleri: asagi sabit, savrulma sinirli, sepette daha siki
            float limit = _sayildi ? basketPushSpeed : maxPushSpeed;
            Vector3 hiz = _govde.linearVelocity;
            hiz.x = Mathf.Clamp(hiz.x, -limit, limit);
            hiz.y = Mathf.Clamp(hiz.y, -_hedefHiz, limit);
            _govde.linearVelocity = hiz;

            if (_transform.position.y < AltSinirY)
            {
                HavuzaDon();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Basket"))
            {
                Yakalandi(other.transform);
            }
            else if (other.CompareTag("KillZone"))
            {
                // Dokulme cezasi
                if (_sayildi && GameManager.Instance != null)
                {
                    GameManager.Instance.ObjeDokuldu(scoreValue);
                }

                HavuzaDon();
            }
        }

        // Sepet bolgesinden cikinca tutunma biter
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Basket"))
            {
                _sepet = null;
            }
        }

        // Yigindaki sayilmis objeye degince o da sayilir (bomba haric)
        private void OnCollisionEnter(Collision collision)
        {
            if (_sayildi || objectType == ObjectType.Bomba)
            {
                return;
            }

            FallingObject diger = collision.collider.GetComponent<FallingObject>();
            if (diger != null && diger._sayildi)
            {
                Yakalandi(diger._sepet);
            }
        }

        private void Yakalandi(Transform sepet)
        {
            _sepet = sepet;

            if (_sayildi)
            {
                return;
            }

            _sayildi = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ObjeToplandi(objectType, scoreValue);
            }

            // Bomba sepette kalmaz
            if (objectType == ObjectType.Bomba)
            {
                HavuzaDon();
                return;
            }

            // Sepette sakinlesme
            _govde.linearDamping = 4f;
            _govde.angularDamping = 6f;
        }

        private void HavuzaDon()
        {
            if (_havuz != null)
            {
                _havuz.Release(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
