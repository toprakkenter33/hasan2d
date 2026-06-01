using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] private InputType inputType;
    bool isGrounded;
    public float _speed;
    public float _jump;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    public Animator animator;
    float horizontalMove = 0f;

    private BoxCollider2D playerCollider;
    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;
    [Header("Crouch Ayarlarý")]
    [SerializeField] private float crouchHeightMultiplier = 0.5f; // Collider %50 küçülsün
    private bool isCrouching = false;


    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false; 
            animator.SetBool("isJumping", true); // Havada olduðun için zýplama animasyonunu açar
        }
    }

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();


        // --- CROUCH ÝÇÝN EKLENEN BAÞLANGIÇ AYARLARI ---
        playerCollider = GetComponent<BoxCollider2D>();
        if (playerCollider != null)
        {
            // Orijinal boyutlarý kaydet ki kalkýnca geri dönebilelim
            originalColliderSize = playerCollider.size;
            originalColliderOffset = playerCollider.offset;
        }
    }
    void Update()
    {
        if (Keyboard.current.rKey.isPressed)
        {
            SceneManager.LoadScene(0);
        }

        if (inputType == InputType.Keyboard)
        {
            if (Keyboard.current.dKey.isPressed)
            {
                transform.position += Vector3.right * Time.deltaTime * _speed;
                sr.flipX = false;
                horizontalMove = 1f;
            }
            else if(Keyboard.current.aKey.isPressed)
            {
                transform.position += Vector3.left * Time.deltaTime * _speed;
                sr.flipX = true;
                horizontalMove = 1f;
            }
            else
            {
                horizontalMove = 0f;
            }

            animator.SetFloat("Speed", horizontalMove);

            if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, _jump);
                animator.SetBool("isJumping", true);
            }

            else if (isGrounded)
            {
                animator.SetBool("isJumping", false);
            }


            if (Keyboard.current.leftCtrlKey.isPressed && isGrounded)
            {
                isCrouching = true;
            }
            else
            {
                isCrouching = false;
            }

            // Animator'a bool deðerini gönder
            animator.SetBool("isCrouching", isCrouching);

            // Fiziksel Collider boyutunu güncelle
            ApplyCrouchPhysics(isCrouching);
        }

        void ApplyCrouchPhysics(bool crouching)
        {
            if (playerCollider == null) return;

            if (crouching)
            {
                // Collider boyutunu yarýya indir (veya multiplier kadar)
                playerCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y * crouchHeightMultiplier);

                // Collider'ýn merkezini (offset) aþaðý kaydýr ki ayaklar yerde kalsýn
                // Bu hesaplama sprite'ýn pivot noktasýna göre deðiþebilir, gerekirse manuel ayarla
                float offsetChange = (originalColliderSize.y - playerCollider.size.y) / 2f;
                playerCollider.offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y - offsetChange);
            }
            else
            {
                // Tuþ býrakýlýnca eski (orijinal) boyutlara geri dön
                playerCollider.size = originalColliderSize;
                playerCollider.offset = originalColliderOffset;
            }
        }
    }
}


    

           


public enum InputType
{
    Keyboard
}