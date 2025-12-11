using UnityEngine;

public class Gate : MonoBehaviour
{
    public bool isOpen = false;
    public float openHeight = 5f;
    public float openSpeed = 2f;

    void Update()
    {
        if (!isOpen && GameManager.Instance.collectedRelics >= GameManager.Instance.totalRelics)
        {
            isOpen = true;
        }

        if (isOpen)
        {
            Vector3 targetPos = new Vector3(transform.position.x, openHeight, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * openSpeed);
        }
    }
}