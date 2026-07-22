using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterRotation : MonoBehaviour
{
    void Update()
    {
        
    }

    public void SetMoveInput(Vector2 _input)
    {
        if (_input.sqrMagnitude < 0.01f)
            return;

        Vector3 direction =
            new Vector3(_input.x, 0.0f, _input.y);

        transform.forward = direction;
    }
}
