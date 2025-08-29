using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public string moveVer = "Vertical";
    public string moveHo = "Horizontal";
    public string rotateAxis = "Horizontal";
    public string fireButton = "Fire1";

    public float movev { get; private set; }
    public float moveh { get; private set; }
    public float rotate { get; private set; }
    public bool fire { get; private set; }

    private void Update()
    {
        //move = 0;
        //rotate = 0;
        //fire = false;

        movev = Input.GetAxis(moveVer);
        moveh = Input.GetAxis(moveHo);
        fire = Input.GetButton(fireButton);
    }



}
