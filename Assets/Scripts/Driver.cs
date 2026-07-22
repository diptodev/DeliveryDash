using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
float steerSpeed=200f;
 float boostSpeed=8f;
 float currentSpeed=6f;
 float regularSpeed=6f;
 bool hasBoosted=false;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boost"))
        {
            currentSpeed=boostSpeed;
        }
       
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
         if (collision.gameObject.CompareTag("Bump"))
        {
            currentSpeed=regularSpeed;
        }
    }
    // Update is called once per frame
    void Update()
    {
        float steer=0f;
        float move=0f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed )
        {
         //Forwards
        move=1f;
        }
        else if (Keyboard.current.sKey.isPressed ||Keyboard.current.downArrowKey.isPressed)
        {
            //backwards
            move=-1f;
        }
          ;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
         //Left
         steer=1f;
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            //right
            steer=-1f;
        }
        float moveSpeedAmount=currentSpeed*move*Time.deltaTime;
        float steerSpeedAmount=steerSpeed*steer*Time.deltaTime;
        transform.Translate(0,moveSpeedAmount,0);
        transform.Rotate(0,0,steerSpeedAmount);
        
    }
}
