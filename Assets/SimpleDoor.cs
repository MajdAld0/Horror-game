using UnityEngine;

public class SimpleDoor : MonoBehaviour
{
    public float openAngle = 90f;
    public float speed = 3f;

    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.rotation;
        openRot = Quaternion.Euler(0, openAngle, 0) * closedRot;
    }

    void Update()
    {
        // حركة الباب
        if (isOpen)
            transform.rotation = Quaternion.Lerp(transform.rotation, openRot, Time.deltaTime * speed);
        else
            transform.rotation = Quaternion.Lerp(transform.rotation, closedRot, Time.deltaTime * speed);

        // زر E + Raycast
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 5f))
            {
                // 🔥 يدعم لو الباب فيه Child
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    isOpen = !isOpen;
                }
            }
        }
    }
}