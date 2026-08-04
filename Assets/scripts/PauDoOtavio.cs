using UnityEngine;

public class PauDoOtavio : MonoBehaviour
{
    [Header("Ajustes de jogabilidade")]
    [Range(1f, 10f)]
    public float sensibilidade = 7f;
    public bool jogador1;

    private Rigidbody2D rb;
    private float moveY;


    void Start()
    {
       rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jogador1)
        {
            moveY = Input.GetAxisRaw("Vertical");
        }
        else
        {
            moveY = Input.GetAxisRaw("Vertical2");
        }
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f, moveY * sensibilidade);
    }


}
