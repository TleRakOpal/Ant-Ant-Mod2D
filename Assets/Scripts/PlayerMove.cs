using UnityEngine;

public class PlayerFullControllerFixed : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    Rigidbody2D rb;
    Vector2 move;

    [Header("Animation")]
    Animator anim;
    SpriteRenderer sr;

    [Header("Camera")]
    public float cameraSmooth = 6f;
    public float cameraZoom = 3.5f;
    public Vector3 camOffset = new Vector3(0, 0, -10);
    Camera cam;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = cameraZoom;

        // ป้องกันการหมุนจาก physics
        if (rb != null) rb.freezeRotation = true;
    }

    void Update()
    {
        // รับอินพุตการเดิน 4 ทิศ
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");

        // ส่งพารามิเตอร์ให้ Animator
        anim.SetFloat("MoveX", move.x);
        anim.SetFloat("MoveY", move.y);
        anim.SetFloat("Speed", move.sqrMagnitude);
    }

    void FixedUpdate()
    {
        // เดิน
        rb.velocity = move.normalized * speed;

        // กล้องตาม
        Vector3 target = transform.position + camOffset;
        cam.transform.position = Vector3.Lerp(cam.transform.position, target, cameraSmooth * Time.deltaTime);
    }

    void LateUpdate()
    {
        // --- บังคับหันใน LateUpdate เพื่อเขียนทับ Animator ถ้า Animator เปลี่ยน flipX ---
        // ถ้าต้องการ "เดินขวาหันขวา / เดินซ้ายหันซ้าย"
        if (move.x > 0.01f)
        {
            sr.flipX = true;    // หันขวา
        }
        else if (move.x < -0.01f)
        {
            sr.flipX = false;     // หันซ้าย
        }
        // ถ้า move.x == 0 แล้วต้องการให้หันตามทิศแนวนอนล่าสุด ให้เก็บค่า lastFacingX (optional)
    }
}
