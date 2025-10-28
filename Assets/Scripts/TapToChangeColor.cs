using UnityEngine;

public class TapToChangeColor : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color currentColor;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        currentColor = objectRenderer.material.color;
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.transform == transform)
                    {
                        ChangeColor();
                    }
                }
            }
        }
    }

    void ChangeColor()
    {
        // Pick a random color each time you tap
        Color newColor = new Color(Random.value, Random.value, Random.value);
        objectRenderer.material.color = newColor;
        currentColor = newColor;
    }
}
