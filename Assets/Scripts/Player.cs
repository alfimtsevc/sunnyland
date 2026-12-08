using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Звуки игрока")]
    public AudioSource PlayerAudio;
    public AudioClip JumpSound;
    public AudioSource WalkSound;
    [Header("Настройка движения")]
    public float speed = 5f; //Скорость бега
    public float jumpForce = 6f; //Сила прыжка
    [Header("Проверка земли")]
    public Transform groundCheck; //Точка под ногами персонажа
    private float groundCheckRadius = 0.2f; //Радиус круга сенсора
    public LayerMask groundLayer; // Слой земли

    private Animator anim;
    private Rigidbody2D rb; // Подключаем физику
    private float horizontal_input; // Переменная для движения по оси X
    public bool isGrounded; // Переменная для проверки земли  
    void Start()
    {
        //Находим компонент физики один раз при старте
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        PlayerAudio = GetComponent<AudioSource>();
    }


    void Update()
    {
        //Считываем нажатия клавиш ( по горизонтале то есть вправо и влево)
        horizontal_input = Input.GetAxisRaw("Horizontal");
        //Задаем движение персонажа с помощью физики по оси x, а по оси Y сохраняем
        rb.linearVelocity = new Vector2(horizontal_input * speed, rb.linearVelocity.y);
        //Разворачиваем персонажа
        Flip();
        //Проверяем стоим ли на земле
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        //Прыгаем, только если нажат Пробел И персонаж на земле!
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            PlayerAudio.PlayOneShot(JumpSound);
        }

        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(horizontal_input));
            anim.SetBool("IsGround", isGrounded);
        }

    }
    private void Flip()
    {
        FootSteps();
        if (horizontal_input > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horizontal_input < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    //Рисуем красный шарик под ногами в окне Scene для настройки
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    private void FootSteps()
    {
        if (WalkSound == null)
        {
            return;
        }
        bool IsWalking = isGrounded && Mathf.Abs(horizontal_input) > 0.1f;
        if (IsWalking)
        {
            if (!WalkSound.isPlaying)
            {
                WalkSound.Play();
            }
        }
        else
        {
            if (WalkSound.isPlaying)
            {
                WalkSound.Stop();
            }
        }
    }
        
}