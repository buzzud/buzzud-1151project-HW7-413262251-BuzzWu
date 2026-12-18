using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float xLimit = 8f;

    private GameDirector director;
    private Quaternion facingRight;

    void Start()
    {
        director = FindFirstObjectByType<GameDirector>();

        // 記錄角色原本朝右的角度
        facingRight = transform.rotation;
    }

    void Update()
    {
        if (director != null && director.gameOver)
            return;

        float move = 0f;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed ||
                Keyboard.current.aKey.isPressed)
                move = -1f;

            if (Keyboard.current.rightArrowKey.isPressed ||
                Keyboard.current.dKey.isPressed)
                move = 1f;
        }
#else
        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
            move = -1f;

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
            move = 1f;
#endif

        // 根據移動方向轉向
        if (move < 0)
        {
            transform.rotation =
                Quaternion.Euler(0, 180, 0) * facingRight;
        }
        else if (move > 0)
        {
            transform.rotation = facingRight;
        }

        // 角色移動
        Vector3 pos = transform.position;

        pos.x += move * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);

        transform.position = pos;
    }

    public void AddMoney(int amount)
    {
        if (director != null)
            director.AddMoney(amount);
    }
}
