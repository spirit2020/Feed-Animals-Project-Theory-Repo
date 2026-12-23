
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {

public InputAction moveAction;
public InputAction fireAction;
public Vector2 moveInput;
public float speed = 10.0f;
public float xRange= 40.0f;
public float zRange= 5.0f;
public GameObject projectilePrefab;

void Start(){
moveAction.Enable();
fireAction.Enable();    
       Debug.Log("Score:0");
        Debug.Log("Lives Remaining:5");

}
  
  void Update() {

moveInput = moveAction.ReadValue<Vector2>();

transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);
transform.Translate(Vector3.forward * moveInput.y * Time.deltaTime * speed);

if (transform.position.x < -xRange) {
transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
}

if (transform.position.z > zRange) {
transform.position = new Vector3(transform.position.x, transform.position.y, zRange);
}

if (transform.position.z < -13) {
transform.position = new Vector3(transform.position.x, transform.position.y, -13);
}


if (transform.position.x > xRange) {
transform.position = new Vector3( xRange, transform.position.y, transform.position.z);
}

if(fireAction.triggered){
                 Debug.Log("Fired A Pizza!!");
     // Launch a projectile from the player
Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
}


}

}