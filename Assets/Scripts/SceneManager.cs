using JetBrains.Annotations;
using System.Collections;
using TMPro;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    //card position
    public int gridRows=3;
    public int gridCols=4;

    public float offsetX = 2f;
    public float offsetY = 2.5f;

    public float originalX = -3f;
    public float originalY = 0;

    public MemoryCard card;

    //card sprite
    public Sprite[] images;
    int[] numbers = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5 };

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI stepText;
    private int score;
    private int step;

    private void Start()
    {
        numbers = ShuffleCards(numbers);
        ArrangeCards();
    }

    private MemoryCard firstRevealedCard;
    private MemoryCard secondRevealedCard;

    public void ArrangeCards()
    {
        for(int i = 0; i < gridRows; i++)
        {
            for(int j = 0; j < gridCols; j++)
            {
                MemoryCard tempCard;
                tempCard = Instantiate(card) as MemoryCard;
                tempCard.GetComponent<MemoryCard>().InitCardImage(numbers[i*gridCols+j],images[numbers[i * gridCols + j]]);
                tempCard.GetComponent<MemoryCard>().Unreveal();
                //tempCard.GetComponent<MemoryCard>().Reveal();

                float posX = (offsetX * j) + originalX;
                float posY = (offsetY * i) + originalY;
                tempCard.transform.position = new Vector3(posX, posY, 0);
            }
        }
    }

    public int[] ShuffleCards(int[] numbers)
    {
        int[] tempNums = numbers.Clone() as int[];
        for(int i = 0;i < tempNums.Length; i++)
        {
            int temp=tempNums[i];
            int r=Random.Range(0, tempNums.Length);
            tempNums[i] = tempNums[r];
            tempNums[r] = temp;
        }
        for(int j=0; j < numbers.Length; j++)
        {
            Debug.Log(tempNums[j]);
        }
        return tempNums;
    }

    public bool CardReveal()
    {
        return secondRevealedCard == null;
    }

    public void CardReveal(MemoryCard card)
    {
        if (firstRevealedCard == null)
        {
            firstRevealedCard = card;
            Debug.Log("FirstRevealedCard ID=" + firstRevealedCard.getID());
            step++;
            stepText.text = "Step:" + score;
            StartCoroutine(CheckMatch());
        }
        else
        {
            secondRevealedCard = card;
            Debug.Log("secondRevealedCard ID=" + secondRevealedCard.getID());
            StartCoroutine(CheckMatch());
        }
    }

    private IEnumerator CheckMatch()
    {
        if (firstRevealedCard.getID() == secondRevealedCard.getID())
        {
            firstRevealedCard.Matched();
            secondRevealedCard.Matched();
            score++;
            scoreText.text = "Score:" + score;
        }
        else
        {
            yield return new WaitForSeconds(1.5f);
            firstRevealedCard.Unreveal();
            secondRevealedCard.Unreveal();
        }
        firstRevealedCard= null;
        secondRevealedCard = null;
    }

}
