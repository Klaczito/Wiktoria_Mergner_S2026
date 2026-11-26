using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Armata : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Slider chargeBar;
    public Transform head;

    public float chargeSpeed = 50f;
    public float maxPower = 10f;
    public float moveSpeed = 3f;

    private float power = 0f;
    private bool charging = false;


    void Update()
    {
        float move = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            head.Rotate(0, 0, 60f * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            head.Rotate(0, 0, -60f * Time.deltaTime);
        }

        transform.Rotate(Vector3.forward * move * moveSpeed);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            charging = true;
        }

        if (charging)
        {
            power += chargeSpeed * Time.deltaTime;
            power = Mathf.Clamp(power, 0, maxPower);

            chargeBar.value = power / maxPower;
        }

        if (Input.GetKeyUp(KeyCode.Space) && charging)
        {
            Shoot();
            charging = false;
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        rb.velocity = firePoint.right * power * 2f;

        power = 0f;
        chargeBar.value = 0f;
    }
}