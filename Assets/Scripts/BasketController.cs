using UnityEngine;
using UnityEngine.InputSystem;

namespace Workshop
{
    [RequireComponent(typeof(Rigidbody))]
    public class BasketController : MonoBehaviour
    {
        [Header("Hareket")]
        [Tooltip("Klavye hareket hizi")]
        [SerializeField] private float moveSpeed = 10f;

        [Tooltip("Isaretliyse fare, degilse klavye")]
        [SerializeField] private bool useMouseControl = false;

        [Tooltip("Kilitli imlec hassasiyeti")]
        [SerializeField] private float mouseSensitivity = 0.01f;

        [Header("Sinirlar")]
        [Tooltip("En sol nokta")]
        [SerializeField] private float minX = -3.5f;

        [Tooltip("En sag nokta")]
        [SerializeField] private float maxX = 3.5f;

        private Camera _kamera;
        private Rigidbody _govde;
        private Plane _oyunDuzlemi;
        private float _fareHedefX;

        private void Awake()
        {
            _kamera = Camera.main;
            _govde = GetComponent<Rigidbody>();
            _oyunDuzlemi = new Plane(Vector3.back, Vector3.zero);
            _fareHedefX = transform.position.x;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            // Tikla -> kilitle, Esc -> birak
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (!useMouseControl)
            {
                return;
            }

            // Kilitliyken delta, degilken isin
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                _fareHedefX += mouse.delta.ReadValue().x * mouseSensitivity;
            }
            else
            {
                _fareHedefX = FareyleHedefX();
            }

            _fareHedefX = Mathf.Clamp(_fareHedefX, minX, maxX);
        }

        // Hareket fizik adiminda
        private void FixedUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.Durum != GameState.Oynaniyor)
            {
                return;
            }

            float hedefX = useMouseControl ? _fareHedefX : KlavyeyleHedefX();
            Vector3 pozisyon = _govde.position;
            pozisyon.x = Mathf.Clamp(hedefX, minX, maxX);
            _govde.MovePosition(pozisyon);
        }

        private float KlavyeyleHedefX()
        {
            float girdi = 0f;
            Keyboard keyboard = Keyboard.current;

            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    girdi -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    girdi += 1f;
                }
            }

            return _govde.position.x + girdi * moveSpeed * Time.fixedDeltaTime;
        }

        // Fare -> oyun duzlemi
        private float FareyleHedefX()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _kamera == null)
            {
                return _govde.position.x;
            }

            Ray isin = _kamera.ScreenPointToRay(mouse.position.ReadValue());
            if (_oyunDuzlemi.Raycast(isin, out float mesafe))
            {
                return isin.GetPoint(mesafe).x;
            }

            return _govde.position.x;
        }
    }
}
