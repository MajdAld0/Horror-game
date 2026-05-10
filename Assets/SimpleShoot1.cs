using UnityEngine;

public class SimpleShoot : MonoBehaviour
{
    public Camera cam;
    public float range = 20f;

    // ملف الصوت
    public AudioClip gunClip;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // تشغيل الصوت
            AudioSource.PlayClipAtPoint(gunClip, transform.position);

            // إطلاق
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                Debug.Log("Hit " + hit.transform.name);

                Enemy enemy = hit.transform.GetComponent<Enemy>();

                if (enemy != null)
                {
                    enemy.Die();
                }
            }
        }
    }
}