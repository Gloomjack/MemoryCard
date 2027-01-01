using UnityEngine;

public class MemoryCard : MonoBehaviour
{
    private int ID;
    public Sprite cardImage;
    public Sprite cardBackImage;
    public SceneManager sceneManager;
    public enum CardState { Reveal,Unreveal,Matched};
    CardState cardState = CardState.Unreveal;

    public void Start()
    {
        sceneManager = GameObject.FindFirstObjectByType<SceneManager>();
    }

    public void OnMouseDown()
    {
        if(cardState == CardState.Unreveal&&cardState!=CardState.Matched&&sceneManager.CardReveal())
        {
            Reveal();
            sceneManager.CardReveal(this);
        }
    }




    public void InitCardImage(int id,Sprite image)
    {
        ID=id;
        cardImage = image;
        Debug.Log("ID:=" + ID);
    }

    public int getID()
    {
        return ID;
    }

    public void Unreveal()
    {
        GetComponent<SpriteRenderer>().sprite = cardBackImage;
        cardState = CardState.Unreveal;
    }

    public void Reveal()
    {
        GetComponent<SpriteRenderer>().sprite= cardImage;
        cardState = CardState.Reveal;
    }

    public void Matched()
    {
        cardState = CardState.Matched;
    }
}
