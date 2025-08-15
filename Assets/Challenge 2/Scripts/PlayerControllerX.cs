using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    private float firingFreeze = 2.0f;
    private float countdown;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Input.GetKeyDown(KeyCode.Space) && countdown <=0)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            countdown = firingFreeze;
        }
        countdown -= Time.deltaTime;
    }
}
