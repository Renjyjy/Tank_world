using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodBag : MonoBehaviour
{
    [Header("旋转设置")]
    [SerializeField] private float speed = 80f;

    [Header("血量设置")]
    [SerializeField] private float bloodHealth = 25;
    
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        TankHealth health = other.gameObject.GetComponentInParent<TankHealth>();
        if (health != null)
        {
            health.Heal(bloodHealth);
            Destroy(gameObject);
        }
    }
}
