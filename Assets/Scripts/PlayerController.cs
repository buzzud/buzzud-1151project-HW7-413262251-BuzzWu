using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float xLimit = 8f;

    private GameDirector director;

    void Start()
    {
        director =
            FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        // 遊戲結束後禁止移動
        if (director != null && director.gameOver)
            return;

        float move = 0f;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed ||
                Keyboard.current.aKey.isPressed)
            {
                move = -1f;
            }

            if (Keyboard.current.rightArrowKey.isPressed ||
                Keyboard.current.dKey.isPressed)
            {
                move = 1f;
            }
        }
#else
        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
        {
            move = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
        {
            move = 1f;
        }
#endif

        Vector3 pos = transform.position;

        pos.x += move * moveSpeed * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);

        transform.position = pos;
    }

    // 接到金幣後通知遊戲導演
    public void AddMoney(int amount)
    {
        if (director != null)
        {
            director.AddMoney(amount);
        }
    }
}