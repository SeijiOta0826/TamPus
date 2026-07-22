using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] 
    private float mfMoveSpeed = 5.0f;

    //Todo : CharacterControllerのインスタンスをここに持ってくる

    void Update()
    {
        
    }

    public void SetMoveInput(Vector2 _input)
    {
        Vector3 move =
            new Vector3(_input.x, 0.0f, _input.y);

        // Todo : CharacterControllerのインスタンスからMove関数を引っ張る / Move(Vector3 _move)
    }
}
