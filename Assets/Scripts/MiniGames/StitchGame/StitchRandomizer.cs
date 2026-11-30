using UnityEngine;

// Parent controller of one "side" of stitches
public class StitchRandomizer : MonoBehaviour
{
    [SerializeField] Transform startPoint;
    [SerializeField] Transform endPoint;

    private Stitch[] children;

    void Awake()
    {
        children = transform.GetComponentsInChildren<Stitch>();
        for (int i = 0; i < children.Length; i++)
        {
            children[i].ResetStitch();
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }
    public void Start()
    {
    }
    public void ResetStitches(int numOfStiches)
    {
        if (numOfStiches > children.Length)
        {
            Debug.Log("Wrong upper bound for stitches");
            return;
        }
        for (int i = 0; i < children.Length; i++)
        {
            children[i].ResetStitch();
            transform.GetChild(i).gameObject.SetActive(i < numOfStiches);
        }

        SetPositions(numOfStiches);
        RandomizeStitches(numOfStiches);
    }
    private void SetPositions(int numOfStiches)
    {
        for (int i = 0; i < numOfStiches; i++)
        {
            float t = (1.0f * i) / (numOfStiches - 1);
            Vector3 pos = Vector3.Lerp(startPoint.localPosition, endPoint.localPosition, t);
            transform.GetChild(i).transform.localPosition = pos;
        }
    }
    private void RandomizeStitches(int numOfStiches)
    {
        for (int i = 0; i < numOfStiches; i++)
        {
            int newSpot = Random.Range(0, numOfStiches);
            // Swapping values
            //(children[newSpot].transform.position, children[i].transform.position) = (children[i].transform.position, children[newSpot].transform.position);
            (transform.GetChild(newSpot).position, transform.GetChild(i).position) = (transform.GetChild(i).position, transform.GetChild(newSpot).position);
        }
    }
}
