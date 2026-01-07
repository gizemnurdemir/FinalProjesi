using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform hedef;
    public float kameraHizi = 0.125f;
    public Vector3 ofset; 

    void LateUpdate()
    {
        if (hedef != null)
        {
            
            Vector3 istenenPozisyon = new Vector3(hedef.position.x + ofset.x, hedef.position.y + ofset.y, transform.position.z);
            
            transform.position = Vector3.Lerp(transform.position, istenenPozisyon, kameraHizi);
        }
    }
}