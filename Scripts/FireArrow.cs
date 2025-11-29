using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Transform firePoint;
    public GameObject arrow;

    public void FireArrow()
    {
        GameObject projectTile = Instantiate(arrow, firePoint.position, arrow.transform.rotation);
        Vector3 origScale = projectTile.transform.localScale;

        projectTile.transform.localScale = new Vector3(

            origScale.x = transform.localScale.x  > 0 ? 1 : -1,
            origScale.y,
            origScale.z
        );
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
