using UnityEngine;

public class KnappTryck : MonoBehaviour
{
    public Transform door;
    public float rackvidd = 5f;
    private bool arOppen = false;

    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, rackvidd))
            {
                if (hit.collider.gameObject.name == "Button" && !arOppen)
                {

                    door.position += new Vector3(0, 4, 0);

                    Renderer knappFarg = hit.collider.GetComponentInChildren<Renderer>();
                    if (knappFarg != null)
                    {
                        knappFarg.material.color = Color.green;
                    }

                    arOppen = true;
                    Debug.Log("Dörren öppnades!");
                }
            }
        }
    }
}