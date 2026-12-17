using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Non utilisé dans la V1. Fait tourner un objet sur lui-même.</summary>
public class Rotator : MonoBehaviour {
	
	void Update ()
    {
        transform.Rotate(new Vector3(30, 0, 0) * Time.deltaTime);
    }
}
