using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{

    private PlayerMovement movement;

    private Vector2 moveInput;
    
    void Update()
    {
        // Todo : 入力情報を取得し、moveInputの値を更新する関数を実装する

        movement.SetMoveInput(moveInput);
    }

    private void Move(Vector3 _move)
    {
        
    }
}
