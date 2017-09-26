using UnityEngine;

public class ShipController : MonoBehaviour {

	void Start ()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        Sprite sprite = Resources.Load<Sprite>("Sprites/ShipSprite2");

        renderer.sprite = sprite;
	}
	
	void Update ()
    {
		
	}
}
